using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Web.ViewModels.Catalog;

public class NavCatalogViewModel
{
    public IReadOnlyList<CategoryDto> Categories { get; set; } = Array.Empty<CategoryDto>();

    public IReadOnlyList<BrandDto> Brands { get; set; } = Array.Empty<BrandDto>();
}
