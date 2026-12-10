using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Reviews;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<ReviewDto>> GetApprovedForProductAsync(int productId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> CreateAsync(string userId, CreateReviewDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<ReviewDto>> GetPendingAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> ApproveAsync(int reviewId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> RejectAsync(int reviewId, CancellationToken ct = default)
        => throw new NotImplementedException();
}