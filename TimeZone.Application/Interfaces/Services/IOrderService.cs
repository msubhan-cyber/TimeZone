using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Dashboard;
using TimeZone.Application.DTOs.Orders;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Interfaces.Services;

public interface IOrderService
{
    Task<Result<PlaceOrderResultDto>> PlaceOrderAsync(string userId, CheckoutDto dto, PaymentUrlsDto urls, CancellationToken ct = default);
    Task<Result<string>> RetryPaymentAsync(string userId, int orderId, PaymentUrlsDto urls, CancellationToken ct = default);
    Task<Result> ConfirmMyOrderPaymentAsync(string userId, int orderId, CancellationToken ct = default);
    Task<Result> ConfirmPaymentByTrackerAsync(string trackerToken, CancellationToken ct = default);
    Task<IReadOnlyList<OrderSummaryDto>> GetMyOrdersAsync(string userId, CancellationToken ct = default);
    Task<OrderDetailsDto?> GetMyOrderAsync(string userId, int orderId, CancellationToken ct = default);
    Task<OrderTrackingDto?> TrackAsync(string userId, int orderId, CancellationToken ct = default);
    Task<Result> CancelMyOrderAsync(string userId, int orderId, CancellationToken ct = default);

    Task<PagedResult<OrderSummaryDto>> GetOrdersAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<OrderDetailsDto?> GetOrderAsync(int orderId, CancellationToken ct = default);
    Task<Result> UpdateStatusAsync(int orderId, OrderStatus newStatus, string? remarks, CancellationToken ct = default);
    Task<Result> ShipAsync(ShipmentDto dto, CancellationToken ct = default);
    Task<Result> MarkDeliveredAsync(int orderId, CancellationToken ct = default);
    Task<Result> MarkCodPaidAsync(int orderId, CancellationToken ct = default);

    Task<SalesReportDto> GetSalesSummaryAsync(DateTime from, DateTime to, CancellationToken ct = default);

    Task<PagedResult<PaymentListItemDto>> GetPaymentsAsync(PaymentStatus? status, PaymentMethod? method, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<PaymentStatsDto> GetPaymentStatsAsync(CancellationToken ct = default);
}