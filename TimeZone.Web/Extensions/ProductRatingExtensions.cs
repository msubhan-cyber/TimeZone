using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Extensions;

public static class ProductRatingExtensions
{
    public const string ViewDataKey = "ProductRatings";

    public static async Task<Dictionary<int, double>> GetRatingsAsync(
        this IReviewService reviewService,
        IEnumerable<int> productIds,
        CancellationToken ct = default)
    {
        var ratings = new Dictionary<int, double>();

        foreach (var id in productIds.Distinct())
        {
            var average = await reviewService.GetAverageRatingAsync(id, ct);

            if (average.HasValue)
                ratings[id] = average.Value;
        }

        return ratings;
    }
}
