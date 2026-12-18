
using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Catalog;

public class ProductFilterDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? BrandId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public Gender? Gender { get; set; }
    public ProductType? ProductType { get; set; }
    public bool InStockOnly { get; set; }
    public string? SortBy { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    // Admin can view inactive products; customers cannot.
    public bool IncludeInactive { get; set; } = false;
}
