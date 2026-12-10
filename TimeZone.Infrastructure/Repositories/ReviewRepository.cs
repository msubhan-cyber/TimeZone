using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<IReadOnlyList<Review>> GetApprovedByProductAsync(int productId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Review>> GetPendingAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Review?> GetByIdWithDetailsAsync(int reviewId, CancellationToken ct = default)
        => throw new NotImplementedException();
}