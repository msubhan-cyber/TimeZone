using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Reviews;

namespace TimeZone.Application.Interfaces.Services;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetApprovedForProductAsync(int productId, CancellationToken ct = default);
    Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default);
    Task<Result> CreateAsync(string userId, CreateReviewDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<ReviewDto>> GetMyReviewsAsync(string userId, CancellationToken ct = default);

    Task<IReadOnlyList<ReviewDto>> GetPendingAsync(CancellationToken ct = default);
    Task<Result> ApproveAsync(int reviewId, CancellationToken ct = default);
    Task<Result> RejectAsync(int reviewId, CancellationToken ct = default);
}