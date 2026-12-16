
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.DTOs.Reviews;

namespace TimeZone.Web.ViewModels.Catalog;

public class ProductDetailsViewModel
{
    public ProductDetailDto Product { get; set; } = null!;

    public IReadOnlyList<ReviewDto> Reviews { get; set; }
        = Array.Empty<ReviewDto>();

    public double? AverageRating { get; set; }
}
