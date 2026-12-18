
using Microsoft.AspNetCore.Http;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.DTOs.Warranties;

namespace TimeZone.Web.ViewModels.Admin;

public class ProductFormViewModel
{
    public ProductFormDto Product { get; set; } = new();

    public List<IFormFile> NewImages { get; set; } = new();

    public IReadOnlyList<ProductImageDto> ExistingImages { get; set; }
        = Array.Empty<ProductImageDto>();

    public IReadOnlyList<CategoryDto> Categories { get; set; }
        = Array.Empty<CategoryDto>();

    public IReadOnlyList<BrandDto> Brands { get; set; }
        = Array.Empty<BrandDto>();

    public IReadOnlyList<WarrantyPolicyDto> WarrantyPolicies { get; set; }
        = Array.Empty<WarrantyPolicyDto>();
}
