using TimeZone.Application.Common;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Order?> GetByIdWithDetailsAsync(int orderId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<PagedResult<Order>> GetPagedAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Order>> GetRecentAsync(int count, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<decimal> GetTotalSalesAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<string> GenerateOrderNumberAsync(CancellationToken ct = default)
        => throw new NotImplementedException();
}