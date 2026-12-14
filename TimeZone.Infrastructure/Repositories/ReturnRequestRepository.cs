using Microsoft.EntityFrameworkCore;
using TimeZone.Application.Common;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ReturnRequestRepository : GenericRepository<ReturnRequest>, IReturnRequestRepository
{
    public ReturnRequestRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<ReturnRequest?> GetByIdWithDetailsAsync(int returnRequestId, CancellationToken ct = default)
        => DbSet
            .Include(r => r.Order)
                .ThenInclude(o => o.Shipment)
            .Include(r => r.Order)
                .ThenInclude(o => o.User)
            .Include(r => r.Items)
                .ThenInclude(i => i.OrderItem)
                    .ThenInclude(oi => oi.Product)
            .AsSplitQuery()
            .FirstOrDefaultAsync(r => r.Id == returnRequestId, ct);

    public async Task<IReadOnlyList<ReturnRequest>> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(r => r.Order)
            .Include(r => r.Items)
                .ThenInclude(i => i.OrderItem)
            .Where(r => r.Order.UserId == userId)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync(ct);

    public async Task<PagedResult<ReturnRequest>> GetPagedAsync(ReturnStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = DbSet
            .AsNoTracking()
            .Include(r => r.Order)
                .ThenInclude(o => o.User)
            .Include(r => r.Items)
                .ThenInclude(i => i.OrderItem)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.RequestedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<ReturnRequest>(items, total, pageNumber, pageSize);
    }

    public async Task<string> GenerateReturnNumberAsync(CancellationToken ct = default)
    {
        var prefix = $"RT-{DateTime.UtcNow:yyyyMMdd}-";
        var countToday = await DbSet.CountAsync(r => r.ReturnNumber.StartsWith(prefix), ct);
        return $"{prefix}{countToday + 1:D4}";
    }
}