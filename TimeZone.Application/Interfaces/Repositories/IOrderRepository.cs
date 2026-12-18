using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Interfaces.Repositories;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetByIdWithDetailsAsync(int orderId, CancellationToken ct = default);
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task<PagedResult<Order>> GetPagedAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetRecentAsync(int count, CancellationToken ct = default);
    Task<decimal> GetTotalSalesAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<string> GenerateOrderNumberAsync(CancellationToken ct = default);
    Task<PagedResult<Payment>> GetPaymentsPagedAsync(PaymentStatus? status, PaymentMethod? method, string? search, int pageNumber, int pageSize, CancellationToken ct = default);
    Task<PaymentStatsDto> GetPaymentStatsAsync(CancellationToken ct = default);
}