using Microsoft.EntityFrameworkCore;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Payments;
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
        => DbSet
            .Include(o => o.User)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.Images)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Review)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Warranty)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ReturnItems)
            .Include(o => o.StatusHistory)
            .Include(o => o.Payments)
            .Include(o => o.Shipment)
            .Include(o => o.ReturnRequests)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

    public Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default)
        => DbSet
            .Include(o => o.StatusHistory)
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, ct);

    public async Task<IReadOnlyList<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(ct);

    public async Task<PagedResult<Order>> GetPagedAsync(OrderStatus? status, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = DbSet.AsNoTracking().Include(o => o.User).Include(o => o.OrderItems).AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o => o.OrderNumber.Contains(term)
                                  || o.ShipName.Contains(term)
                                  || o.ShipPhone.Contains(term)
                                  || (o.User.Email != null && o.User.Email.Contains(term)));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Order>(items, total, pageNumber, pageSize);
    }

    public async Task<IReadOnlyList<Order>> GetRecentAsync(int count, CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(o => o.User)
            .OrderByDescending(o => o.OrderDate)
            .Take(count)
            .ToListAsync(ct);

    public async Task<decimal> GetTotalSalesAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => await DbSet
            .Where(o => o.OrderDate >= from
                     && o.OrderDate < to
                     && o.Status != OrderStatus.Cancelled
                     && o.Status != OrderStatus.Returned)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;

    public async Task<string> GenerateOrderNumberAsync(CancellationToken ct = default)
    {
        var prefix = $"TZ-{DateTime.UtcNow:yyyyMMdd}-";
        var countToday = await DbSet.CountAsync(o => o.OrderNumber.StartsWith(prefix), ct);
        return $"{prefix}{countToday + 1:D4}";
    }

    public async Task<PagedResult<Payment>> GetPaymentsPagedAsync(PaymentStatus? status, PaymentMethod? method, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 20;

        var query = Context.Payments
            .AsNoTracking()
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        if (method.HasValue)
            query = query.Where(p => p.Method == method.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Order.OrderNumber.Contains(term)
                                  || (p.TransactionRef != null && p.TransactionRef.Contains(term))
                                  || p.Order.ShipName.Contains(term)
                                  || (p.Order.User.Email != null && p.Order.User.Email.Contains(term)));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Payment>(items, total, pageNumber, pageSize);
    }

    public async Task<PaymentStatsDto> GetPaymentStatsAsync(CancellationToken ct = default)
    {
        var payments = Context.Payments.AsNoTracking();

        var totalPaid = await payments
            .Where(p => p.Status == PaymentStatus.Paid)
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var paidCount = await payments.CountAsync(p => p.Status == PaymentStatus.Paid, ct);
        var pendingCount = await payments.CountAsync(p => p.Status == PaymentStatus.Pending, ct);
        var failedCount = await payments.CountAsync(p => p.Status == PaymentStatus.Failed, ct);

        return new PaymentStatsDto(totalPaid, paidCount, pendingCount, failedCount);
    }
}