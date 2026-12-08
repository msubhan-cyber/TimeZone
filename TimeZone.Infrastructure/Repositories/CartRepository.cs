using Microsoft.EntityFrameworkCore;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default)
        => DbSet.FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public Task<Cart?> GetByUserIdWithItemsAsync(string userId, CancellationToken ct = default)
        => DbSet
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.Images)
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public async Task<int> GetItemCountAsync(string userId, CancellationToken ct = default)
        => await DbSet
            .Where(c => c.UserId == userId)
            .SelectMany(c => c.Items)
            .SumAsync(i => (int?)i.Quantity, ct) ?? 0;
}