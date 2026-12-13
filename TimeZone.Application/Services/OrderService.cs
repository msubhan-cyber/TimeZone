using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly StoreSettings _settings;

    public OrderService(IUnitOfWork unitOfWork, IPaymentService paymentService, StoreSettings settings)
    {
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _settings = settings;
    }

    public async Task<Result<PlaceOrderResultDto>> PlaceOrderAsync(string userId, CheckoutDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.ShipName) ||
            string.IsNullOrWhiteSpace(dto.ShipPhone) ||
            string.IsNullOrWhiteSpace(dto.ShipAddress) ||
            string.IsNullOrWhiteSpace(dto.ShipCity))
            return Result.Failure<PlaceOrderResultDto>("Please enter the full delivery address.");

        if (dto.PaymentMethod == PaymentMethod.Online && string.IsNullOrWhiteSpace(dto.CardNumber))
            return Result.Failure<PlaceOrderResultDto>("Please enter your card details.");

        var cart = await _unitOfWork.Carts.GetByUserIdWithItemsAsync(userId, ct);
        if (cart is null || cart.Items.Count == 0)
            return Result.Failure<PlaceOrderResultDto>("Your cart is empty.");

        foreach (var item in cart.Items)
        {
            if (!item.Product.IsActive)
                return Result.Failure<PlaceOrderResultDto>($"{item.Product.Name} is no longer available. Please remove it from your cart.");

            if (item.Quantity > item.Product.StockQuantity)
                return Result.Failure<PlaceOrderResultDto>($"Only {item.Product.StockQuantity} of {item.Product.Name} left in stock. Please update your cart.");
        }

        var order = new Order
        {
            OrderNumber = await _unitOfWork.Orders.GenerateOrderNumberAsync(ct),
            UserId = userId,
            PaymentMethod = dto.PaymentMethod,
            Status = OrderStatus.Pending,
            ShipName = dto.ShipName.Trim(),
            ShipPhone = dto.ShipPhone.Trim(),
            ShipAddress = dto.ShipAddress.Trim(),
            ShipCity = dto.ShipCity.Trim(),
            ShipPostalCode = string.IsNullOrWhiteSpace(dto.ShipPostalCode) ? null : dto.ShipPostalCode.Trim()
        };

        foreach (var item in cart.Items)
        {
            var product = item.Product;
            var unitPrice = product.DiscountPrice ?? product.Price;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = unitPrice,
                Quantity = item.Quantity,
                LineTotal = unitPrice * item.Quantity
            });

            order.SubTotal += product.Price * item.Quantity;
            order.DiscountAmount += (product.Price - unitPrice) * item.Quantity;

            product.StockQuantity -= item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            order.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = StockMovementType.Sale,
                QuantityChange = -item.Quantity,
                Note = $"Order {order.OrderNumber}"
            });
        }

        order.DeliveryCharge = _settings.DeliveryCharge;
        order.TotalAmount = order.SubTotal - order.DiscountAmount + order.DeliveryCharge;
        order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.Pending, Remarks = "Order placed." });

        var paymentSucceeded = false;
        var message = "Your order has been placed. Please pay in cash on delivery.";

        if (dto.PaymentMethod == PaymentMethod.COD)
        {
            order.Payments.Add(new Payment
            {
                Method = PaymentMethod.COD,
                Amount = order.TotalAmount,
                Status = PaymentStatus.Pending
            });
        }
        else
        {
            var result = await _paymentService.ProcessAsync(ToPaymentRequest(dto, order.TotalAmount), ct);
            AddPaymentAttempt(order, result);
            paymentSucceeded = result.Succeeded;
            message = result.Succeeded
                ? "Payment successful. Your order has been confirmed."
                : $"Your order was placed but the payment failed: {result.Message} You can retry the payment from your order page.";
        }

        foreach (var item in cart.Items.ToList())
            _unitOfWork.Repository<CartItem>().Remove(item);

        cart.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Orders.AddAsync(order, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result.Success(new PlaceOrderResultDto(order.Id, order.OrderNumber, paymentSucceeded, message));
    }

    public async Task<Result> RetryPaymentAsync(string userId, int orderId, PaymentRequestDto card, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null || order.UserId != userId)
            return Result.Failure("Order not found.");

        if (!CanRetryPayment(order))
            return Result.Failure("This order does not need a payment.");

        card.OrderId = order.Id;
        card.Amount = order.TotalAmount;

        var result = await _paymentService.ProcessAsync(card, ct);
        AddPaymentAttempt(order, result);
        await _unitOfWork.SaveChangesAsync(ct);

        return result.Succeeded ? Result.Success() : Result.Failure(result.Message);
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> GetMyOrdersAsync(string userId, CancellationToken ct = default)
    {
        var orders = await _unitOfWork.Orders.GetByUserIdAsync(userId, ct);
        return orders.Select(ToSummary).ToList();
    }

    public async Task<OrderDetailsDto?> GetMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        return order is null || order.UserId != userId ? null : ToDetails(order);
    }

    public async Task<OrderTrackingDto?> TrackAsync(string userId, int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null || order.UserId != userId)
            return null;

        return new OrderTrackingDto(order.Id, order.OrderNumber, order.Status, History(order), ToShipmentDto(order.Shipment));
    }

    public async Task<Result> CancelMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null || order.UserId != userId)
            return Result.Failure("Order not found.");

        if (order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
            return Result.Failure("This order can no longer be cancelled.");

        Cancel(order, "Cancelled by the customer.");
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<PagedResult<OrderSummaryDto>> GetOrdersAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var page = await _unitOfWork.Orders.GetPagedAsync(status, search, pageNumber, pageSize, ct);
        var items = page.Items.Select(ToSummary).ToList();
        return new PagedResult<OrderSummaryDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    public async Task<OrderDetailsDto?> GetOrderAsync(int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        return order is null ? null : ToDetails(order);
    }

    public async Task<Result> UpdateStatusAsync(int orderId, OrderStatus newStatus, string? remarks, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        var allowed = order.Status switch
        {
            OrderStatus.Pending => new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
            OrderStatus.Confirmed => new[] { OrderStatus.Processing, OrderStatus.Cancelled },
            OrderStatus.Processing => new[] { OrderStatus.Cancelled },
            _ => Array.Empty<OrderStatus>()
        };

        if (!allowed.Contains(newStatus))
            return Result.Failure($"An order that is {order.Status} cannot be changed to {newStatus}.");

        if (newStatus == OrderStatus.Confirmed &&
            order.PaymentMethod == PaymentMethod.Online &&
            !order.Payments.Any(p => p.Status == PaymentStatus.Paid))
            return Result.Failure("This online order has not been paid yet.");

        if (newStatus == OrderStatus.Cancelled)
        {
            Cancel(order, string.IsNullOrWhiteSpace(remarks) ? "Cancelled by the store." : remarks.Trim());
        }
        else
        {
            order.Status = newStatus;
            order.StatusHistory.Add(new OrderStatusHistory
            {
                Status = newStatus,
                Remarks = string.IsNullOrWhiteSpace(remarks) ? null : remarks.Trim()
            });
        }

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> ShipAsync(ShipmentDto dto, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(dto.OrderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        if (order.Status is not (OrderStatus.Confirmed or OrderStatus.Processing))
            return Result.Failure("Only confirmed or processing orders can be shipped.");

        if (order.Shipment is not null)
            return Result.Failure("This order has already been shipped.");

        if (string.IsNullOrWhiteSpace(dto.CourierName))
            return Result.Failure("Please enter the courier name.");

        var trackingNumber = string.IsNullOrWhiteSpace(dto.TrackingNumber) ? null : dto.TrackingNumber.Trim();

        if (trackingNumber is not null &&
            await _unitOfWork.Repository<Shipment>().AnyAsync(s => s.TrackingNumber == trackingNumber, ct))
            return Result.Failure("This tracking number is already used by another order.");

        order.Shipment = new Shipment
        {
            CourierName = dto.CourierName.Trim(),
            TrackingNumber = trackingNumber,
            EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
            ShippedAt = DateTime.UtcNow
        };

        order.Status = OrderStatus.Shipped;
        order.StatusHistory.Add(new OrderStatusHistory
        {
            Status = OrderStatus.Shipped,
            Remarks = trackingNumber is null
                ? $"Shipped with {order.Shipment.CourierName}."
                : $"Shipped with {order.Shipment.CourierName}, tracking number {trackingNumber}."
        });

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkDeliveredAsync(int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        if (order.Status != OrderStatus.Shipped || order.Shipment is null)
            return Result.Failure("Only shipped orders can be marked as delivered.");

        var deliveredAt = DateTime.UtcNow;
        order.Shipment.DeliveredAt = deliveredAt;
        order.Status = OrderStatus.Delivered;
        order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.Delivered, Remarks = "Delivered to the customer." });

        await IssueWarrantiesAsync(order, deliveredAt, ct);

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> MarkCodPaidAsync(int orderId, CancellationToken ct = default)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null)
            return Result.Failure("Order not found.");

        if (order.PaymentMethod != PaymentMethod.COD)
            return Result.Failure("This is not a cash on delivery order.");

        if (order.Status == OrderStatus.Cancelled)
            return Result.Failure("This order has been cancelled.");

        var payment = order.Payments.FirstOrDefault(p => p.Status == PaymentStatus.Pending);
        if (payment is null)
            return Result.Failure("There is no pending cash payment for this order.");

        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<SalesReportDto> GetSalesSummaryAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var orderCount = await _unitOfWork.Orders.CountAsync(o =>
            o.OrderDate >= from &&
            o.OrderDate < to &&
            o.Status != OrderStatus.Cancelled &&
            o.Status != OrderStatus.Returned, ct);

        var totalSales = await _unitOfWork.Orders.GetTotalSalesAsync(from, to, ct);
        var average = orderCount == 0 ? 0m : Math.Round(totalSales / orderCount, 2);

        return new SalesReportDto(from, to, orderCount, totalSales, average);
    }

    private void Cancel(Order order, string remarks)
    {
        foreach (var item in order.OrderItems)
        {
            item.Product.StockQuantity += item.Quantity;
            item.Product.UpdatedAt = DateTime.UtcNow;

            order.StockMovements.Add(new StockMovement
            {
                ProductId = item.ProductId,
                MovementType = StockMovementType.Return,
                QuantityChange = item.Quantity,
                Note = $"Order {order.OrderNumber} cancelled"
            });
        }

        foreach (var payment in order.Payments.Where(p => p.Status == PaymentStatus.Paid))
            payment.Status = PaymentStatus.Refunded;

        order.Status = OrderStatus.Cancelled;
        order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.Cancelled, Remarks = remarks });
    }

    private async Task IssueWarrantiesAsync(Order order, DateTime deliveredAt, CancellationToken ct)
    {
        var startDate = DateOnly.FromDateTime(deliveredAt);

        foreach (var item in order.OrderItems)
        {
            if (item.Warranty is not null || item.Product.WarrantyPolicyId is not int policyId)
                continue;

            var policy = await _unitOfWork.Repository<WarrantyPolicy>().GetByIdAsync(policyId, ct);
            if (policy is null || !policy.IsActive)
                continue;

            item.Warranty = new Warranty
            {
                WarrantyNumber = $"WR-{startDate:yyyyMMdd}-{item.Id:D6}",
                WarrantyPolicyId = policy.Id,
                StartDate = startDate,
                EndDate = startDate.AddMonths(policy.DurationMonths),
                Status = WarrantyStatus.Active
            };
        }
    }

    private static void AddPaymentAttempt(Order order, PaymentResultDto result)
    {
        order.Payments.Add(new Payment
        {
            Method = PaymentMethod.Online,
            Amount = order.TotalAmount,
            Status = result.Succeeded ? PaymentStatus.Paid : PaymentStatus.Failed,
            TransactionRef = result.TransactionRef,
            PaidAt = result.Succeeded ? DateTime.UtcNow : null
        });

        if (result.Succeeded)
        {
            order.Status = OrderStatus.Confirmed;
            order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.Confirmed, Remarks = "Online payment received." });
        }
    }

    private static PaymentRequestDto ToPaymentRequest(CheckoutDto dto, decimal amount) => new()
    {
        Amount = amount,
        CardHolderName = dto.CardHolderName ?? string.Empty,
        CardNumber = dto.CardNumber ?? string.Empty,
        ExpiryMonth = dto.ExpiryMonth ?? 0,
        ExpiryYear = dto.ExpiryYear ?? 0,
        Cvv = dto.Cvv ?? string.Empty
    };

    private static bool CanRetryPayment(Order order)
        => order.PaymentMethod == PaymentMethod.Online
           && order.Status == OrderStatus.Pending
           && !order.Payments.Any(p => p.Status == PaymentStatus.Paid);

    private bool IsWithinReturnPeriod(Order order)
        => order.Status == OrderStatus.Delivered
           && order.Shipment?.DeliveredAt is DateTime deliveredAt
           && DateTime.UtcNow <= deliveredAt.AddDays(_settings.ReturnPeriodDays);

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

    private static OrderSummaryDto ToSummary(Order order)
        => new(
            order.Id,
            order.OrderNumber,
            order.OrderDate,
            order.Status,
            order.PaymentMethod,
            order.OrderItems.Sum(i => i.Quantity),
            order.TotalAmount,
            order.User?.FullName ?? string.Empty);

    private OrderDetailsDto ToDetails(Order order)
    {
        var returnable = ReturnableQuantities(order);
        var withinReturnPeriod = IsWithinReturnPeriod(order);

        var items = order.OrderItems
            .Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.ProductName,
                PrimaryImage(i.Product),
                i.UnitPrice,
                i.Quantity,
                i.LineTotal,
                order.Status == OrderStatus.Delivered && i.Review is null,
                i.Warranty is not null,
                withinReturnPeriod ? returnable[i.Id] : 0))
            .ToList();

        var payments = order.Payments
            .OrderBy(p => p.CreatedAt)
            .Select(p => new PaymentDto(p.Id, p.Method, p.Amount, p.Status, p.TransactionRef, p.CreatedAt, p.PaidAt))
            .ToList();

        var latestPaymentStatus = order.Payments
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefault()?.Status;

        return new OrderDetailsDto(
            order.Id,
            order.OrderNumber,
            order.OrderDate,
            order.Status,
            order.PaymentMethod,
            latestPaymentStatus,
            order.SubTotal,
            order.DiscountAmount,
            order.DeliveryCharge,
            order.TotalAmount,
            order.ShipName,
            order.ShipPhone,
            order.ShipAddress,
            order.ShipCity,
            order.ShipPostalCode,
            order.User?.FullName ?? string.Empty,
            order.User?.Email,
            items,
            payments,
            History(order),
            ToShipmentDto(order.Shipment),
            order.Status is OrderStatus.Pending or OrderStatus.Confirmed,
            withinReturnPeriod && returnable.Values.Any(q => q > 0),
            CanRetryPayment(order));
    }

    private static IReadOnlyList<OrderStatusStepDto> History(Order order)
        => order.StatusHistory
            .OrderBy(h => h.ChangedAt)
            .Select(h => new OrderStatusStepDto(h.Status, h.Remarks, h.ChangedAt))
            .ToList();

    private static ShipmentDto? ToShipmentDto(Shipment? shipment)
        => shipment is null
            ? null
            : new ShipmentDto
            {
                OrderId = shipment.OrderId,
                CourierName = shipment.CourierName,
                TrackingNumber = shipment.TrackingNumber,
                EstimatedDeliveryDate = shipment.EstimatedDeliveryDate,
                ShippedAt = shipment.ShippedAt,
                DeliveredAt = shipment.DeliveredAt
            };

    private static string? PrimaryImage(Product product)
        => product.Images
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.SortOrder)
            .Select(i => i.ImageUrl)
            .FirstOrDefault();
}