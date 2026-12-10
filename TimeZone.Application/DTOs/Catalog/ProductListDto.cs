using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Catalog
{
    public record ProductListDto(
    int Id, string Name, string BrandName, string CategoryName,
    decimal Price, decimal? DiscountPrice, string? PrimaryImageUrl, bool InStock);
}
