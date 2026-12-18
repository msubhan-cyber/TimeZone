using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Application.Interfaces.Repositories;

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<IReadOnlyList<Review>> GetApprovedByProductAsync(int productId, CancellationToken ct = default);
    Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default);
    Task<IReadOnlyList<Review>> GetPendingAsync(CancellationToken ct = default);
    Task<Review?> GetByIdWithDetailsAsync(int reviewId, CancellationToken ct = default);
    Task<IReadOnlyList<Review>> GetByUserAsync(string userId, CancellationToken ct = default);
}