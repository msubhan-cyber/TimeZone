
using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Web.ViewModels.Catalog;

public class CompareViewModel
{
    public IReadOnlyList<ProductDetailDto> Products { get; set; }
        = Array.Empty<ProductDetailDto>();

    public int MaxProducts { get; set; } = 4;
}
