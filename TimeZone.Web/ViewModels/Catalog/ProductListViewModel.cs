
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Web.ViewModels.Catalog;

public class ProductListViewModel
{
    public PagedResult<ProductListDto> Products { get; set; } = null!;

    public ProductFilterDto Filter { get; set; } = new();

    public IReadOnlyList<CategoryDto> Categories { get; set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<BrandDto> Brands { get; set; }
        = Array.Empty<BrandDto>();
}
