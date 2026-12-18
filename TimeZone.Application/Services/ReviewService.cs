using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Reviews;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Entities.Shopping;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ReviewDto>> GetApprovedForProductAsync(int productId, CancellationToken ct = default)
    {
        var reviews = await _unitOfWork.Reviews.GetApprovedByProductAsync(productId, ct);
        return reviews.Select(ToDto).ToList();
    }

    public Task<double?> GetAverageRatingAsync(int productId, CancellationToken ct = default)
        => _unitOfWork.Reviews.GetAverageRatingAsync(productId, ct);

    public async Task<Result> CreateAsync(string userId, CreateReviewDto dto, CancellationToken ct = default)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return Result.Failure("Rating must be between 1 and 5.");

        var orderItem = await _unitOfWork.Repository<OrderItem>().GetByIdAsync(dto.OrderItemId, ct);
        if (orderItem is null)
            return Result.Failure("Order item not found.");

        var order = await _unitOfWork.Orders.GetByIdAsync(orderItem.OrderId, ct);
        if (order is null || order.UserId != userId)
            return Result.Failure("Order item not found.");

        if (order.Status != OrderStatus.Delivered)
            return Result.Failure("You can review a product only after it has been delivered.");

        if (await _unitOfWork.Reviews.AnyAsync(r => r.OrderItemId == orderItem.Id, ct))
            return Result.Failure("You have already reviewed this product for this order.");

        var review = new Review
        {
            ProductId = orderItem.ProductId,
            UserId = userId,
            OrderItemId = orderItem.Id,
            Rating = dto.Rating,
            Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim(),
            Status = ReviewStatus.Pending
        };

        await _unitOfWork.Reviews.AddAsync(review, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ReviewDto>> GetMyReviewsAsync(string userId, CancellationToken ct = default)
    {
        var reviews = await _unitOfWork.Reviews.GetByUserAsync(userId, ct);
        return reviews.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<ReviewDto>> GetPendingAsync(CancellationToken ct = default)
    {
        var reviews = await _unitOfWork.Reviews.GetPendingAsync(ct);
        return reviews.Select(ToDto).ToList();
    }

    public Task<Result> ApproveAsync(int reviewId, CancellationToken ct = default)
        => ModerateAsync(reviewId, ReviewStatus.Approved, ct);

    public Task<Result> RejectAsync(int reviewId, CancellationToken ct = default)
        => ModerateAsync(reviewId, ReviewStatus.Rejected, ct);

    private async Task<Result> ModerateAsync(int reviewId, ReviewStatus newStatus, CancellationToken ct)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId, ct);
        if (review is null)
            return Result.Failure("Review not found.");

        if (review.Status != ReviewStatus.Pending)
            return Result.Failure("This review has already been moderated.");

        review.Status = newStatus;
        review.ModeratedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    private static ReviewDto ToDto(Review review)
        => new(
            review.Id,
            review.ProductId,
            review.Product?.Name ?? string.Empty,
            review.User?.FullName ?? string.Empty,
            review.Rating,
            review.Comment,
            review.Status,
            review.CreatedAt);
}