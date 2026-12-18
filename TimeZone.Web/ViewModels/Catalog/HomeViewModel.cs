using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Web.ViewModels.Catalog;

public class HomeViewModel
{
    public IReadOnlyList<ProductListDto> NewArrivals { get; set; } = Array.Empty<ProductListDto>();

    public IReadOnlyList<ProductListDto> BestSellers { get; set; } = Array.Empty<ProductListDto>();

    public IReadOnlyList<ProductListDto> OnSale { get; set; } = Array.Empty<ProductListDto>();

    public IReadOnlyList<BrandDto> Brands { get; set; } = Array.Empty<BrandDto>();
}
