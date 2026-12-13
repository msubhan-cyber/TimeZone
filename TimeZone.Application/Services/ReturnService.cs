using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Returns;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class ReturnService : IReturnService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly StoreSettings _settings;

    public ReturnService(IUnitOfWork unitOfWork, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public async Task<Result<string>> CreateAsync(string userId, CreateReturnDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Reason))
            return Result.Failure<string>("Please tell us why you want to return the items.");

        var selected = dto.Items.Where(i => i.Quantity > 0).ToList();
        if (selected.Count == 0)
            return Result.Failure<string>("Please select at least one item to return.");

        if (selected.Select(i => i.OrderItemId).Distinct().Count() != selected.Count)
            return Result.Failure<string>("Each item can be selected only once.");

        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(dto.OrderId, ct);
        if (order is null || order.UserId != userId)
            return Result.Failure<string>("Order not found.");

        if (order.Status != OrderStatus.Delivered || order.Shipment?.DeliveredAt is not DateTime deliveredAt)
            return Result.Failure<string>("Only delivered orders can be returned.");

        if (DateTime.UtcNow > deliveredAt.AddDays(_settings.ReturnPeriodDays))
            return Result.Failure<string>($"Returns are accepted only within {_settings.ReturnPeriodDays} days of delivery.");

        var returnable = ReturnableQuantities(order);

        foreach (var line in selected)
        {
            if (!returnable.TryGetValue(line.OrderItemId, out var available))
                return Result.Failure<string>("One of the selected items is not part of this order.");

            if (line.Quantity > available)
            {
                var name = order.OrderItems.First(i => i.Id == line.OrderItemId).ProductName;
                return Result.Failure<string>($"You can return at most {available} of {name}.");
            }
        }

        var request = new ReturnRequest
        {
            ReturnNumber = await _unitOfWork.ReturnRequests.GenerateReturnNumberAsync(ct),
            OrderId = order.Id,
            Reason = dto.Reason.Trim(),
            Status = ReturnStatus.Requested,
            RefundStatus = RefundStatus.NotApplicable
        };

        foreach (var line in selected)
            request.Items.Add(new ReturnItem { OrderItemId = line.OrderItemId, Quantity = line.Quantity });

        await _unitOfWork.ReturnRequests.AddAsync(request, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(request.ReturnNumber);
    }

    public async Task<IReadOnlyList<ReturnRequestDto>> GetMyReturnsAsync(string userId, CancellationToken ct = default)
    {
        var requests = await _unitOfWork.ReturnRequests.GetByUserIdAsync(userId, ct);
        return requests.Select(ToDto).ToList();
    }

    public async Task<ReturnRequestDto?> GetMyReturnAsync(string userId, int returnRequestId, CancellationToken ct = default)
    {
        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return null;

        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(request.OrderId, ct);
        return order is null || order.UserId != userId ? null : ToDto(request);
    }

    public async Task<PagedResult<ReturnRequestDto>> GetReturnsAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var page = await _unitOfWork.ReturnRequests.GetPagedAsync(status, pageNumber, pageSize, ct);
        var items = page.Items.Select(ToDto).ToList();
        return new PagedResult<ReturnRequestDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    public async Task<ReturnRequestDto?> GetReturnAsync(int returnRequestId, CancellationToken ct = default)
    {
        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return null;

        await _unitOfWork.Orders.GetByIdWithDetailsAsync(request.OrderId, ct);
        return ToDto(request);
    }

    public async Task<Result> ApproveAsync(int returnRequestId, string? remarks, CancellationToken ct = default)
    {
        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return Result.Failure("Return request not found.");

        if (request.Status != ReturnStatus.Requested)
            return Result.Failure("Only new return requests can be approved.");

        request.Status = ReturnStatus.Approved;
        request.RefundStatus = RefundStatus.Pending;
        request.AdminRemarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim();
        request.ProcessedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RejectAsync(int returnRequestId, string remarks, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(remarks))
            return Result.Failure("Please give a reason for rejecting this return.");

        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return Result.Failure("Return request not found.");

        if (request.Status != ReturnStatus.Requested)
            return Result.Failure("Only new return requests can be rejected.");

        request.Status = ReturnStatus.Rejected;
        request.RefundStatus = RefundStatus.NotApplicable;
        request.AdminRemarks = remarks.Trim();
        request.ProcessedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkReceivedAsync(int returnRequestId, CancellationToken ct = default)
    {
        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return Result.Failure("Return request not found.");

        if (request.Status != ReturnStatus.Approved)
            return Result.Failure("Only approved returns can be marked as received.");

        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(request.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        foreach (var returnItem in request.Items)
        {
            var orderItem = order.OrderItems.FirstOrDefault(i => i.Id == returnItem.OrderItemId);
            if (orderItem is null)
                continue;

            var product = await _unitOfWork.Repository<Product>().GetByIdAsync(orderItem.ProductId, ct);
            if (product is null)
                continue;

            product.StockQuantity += returnItem.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Repository<StockMovement>().AddAsync(new StockMovement
            {
                ProductId = product.Id,
                OrderId = order.Id,
                MovementType = StockMovementType.Return,
                QuantityChange = returnItem.Quantity,
                Note = $"Return {request.ReturnNumber}"
            }, ct);
        }

        request.Status = ReturnStatus.Received;
        request.ProcessedAt = DateTime.UtcNow;

        var returnable = ReturnableQuantities(order);
        if (returnable.Values.All(q => q == 0))
        {
            order.Status = OrderStatus.Returned;
            order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.Returned, Remarks = $"All items returned ({request.ReturnNumber})." });
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> RefundAsync(int returnRequestId, decimal? amount, string? remarks, CancellationToken ct = default)
    {
        var request = await _unitOfWork.ReturnRequests.GetByIdWithDetailsAsync(returnRequestId, ct);
        if (request is null)
            return Result.Failure("Return request not found.");

        if (request.Status != ReturnStatus.Received)
            return Result.Failure("Refund can be given only after the items are received.");

        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(request.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        var itemsValue = request.Items.Sum(ri =>
        {
            var orderItem = order.OrderItems.FirstOrDefault(i => i.Id == ri.OrderItemId);
            return orderItem is null ? 0m : orderItem.UnitPrice * ri.Quantity;
        });

        var refundAmount = amount ?? itemsValue;

        if (refundAmount <= 0)
            return Result.Failure("Refund amount must be greater than zero.");

        if (refundAmount > order.TotalAmount)
            return Result.Failure("Refund amount cannot be more than the order total.");

        request.RefundAmount = refundAmount;
        request.RefundStatus = RefundStatus.Refunded;
        request.Status = ReturnStatus.Refunded;
        request.ProcessedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(remarks))
            request.AdminRemarks = remarks.Trim();

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static Dictionary<int, int> ReturnableQuantities(Order order)
    {
        var rejected = order.ReturnRequests
            .Where(r => r.Status == ReturnStatus.Rejected)
            .Select(r => r.Id)
            .ToHashSet();

        return order.OrderItems.ToDictionary(
            i => i.Id,
            i => i.Quantity - i.ReturnItems.Where(ri => !rejected.Contains(ri.ReturnRequestId)).Sum(ri => ri.Quantity));
    }

    private static ReturnRequestDto ToDto(ReturnRequest request)
    {
        var items = request.Items
            .Select(ri => new ReturnItemDto(
                ri.OrderItemId,
                ri.OrderItem?.ProductName ?? string.Empty,
                ri.Quantity,
                ri.OrderItem?.UnitPrice ?? 0m))
            .ToList();

        return new ReturnRequestDto(
            request.Id,
            request.ReturnNumber,
            request.OrderId,
            request.Order?.OrderNumber ?? string.Empty,
            request.Order?.User?.FullName ?? string.Empty,
            request.Reason,
            request.Status,
            request.RefundAmount,
            request.RefundStatus,
            request.AdminRemarks,
            request.RequestedAt,
            request.ProcessedAt,
            items);
    }
}