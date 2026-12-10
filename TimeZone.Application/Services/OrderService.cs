using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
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

    public Task<Result<PlaceOrderResultDto>> PlaceOrderAsync(string userId, CheckoutDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> RetryPaymentAsync(string userId, int orderId, PaymentRequestDto card, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<OrderSummaryDto>> GetMyOrdersAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrderDetailsDto?> GetMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrderTrackingDto?> TrackAsync(string userId, int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> CancelMyOrderAsync(string userId, int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<PagedResult<OrderSummaryDto>> GetOrdersAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<OrderDetailsDto?> GetOrderAsync(int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> UpdateStatusAsync(int orderId, OrderStatus newStatus, string? remarks, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> ShipAsync(ShipmentDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> MarkDeliveredAsync(int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> MarkCodPaidAsync(int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<SalesReportDto> GetSalesSummaryAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => throw new NotImplementedException();
}