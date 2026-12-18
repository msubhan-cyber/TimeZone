using Microsoft.EntityFrameworkCore;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Review>> GetApprovedByProductAsync(int productId, CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Product)
            .Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default)
        => DbSet
            .Where(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
            .AverageAsync(r => (double?)r.Rating, ct);

    public async Task<IReadOnlyList<Review>> GetPendingAsync(CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.User)
            .Where(r => r.Status == ReviewStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(ct);

    public Task<Review?> GetByIdWithDetailsAsync(int reviewId, CancellationToken ct = default)
        => DbSet
            .Include(r => r.Product)
            .Include(r => r.User)
            .Include(r => r.OrderItem)
            .FirstOrDefaultAsync(r => r.Id == reviewId, ct);

    public async Task<IReadOnlyList<Review>> GetByUserAsync(string userId, CancellationToken ct = default)
        => await DbSet
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.User)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);
}