using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Catalog
{
    public record WatchComparisonDto(
    int ProductId, string Name, string BrandName, string? ImageUrl,
    decimal Price, decimal? DiscountPrice,
    string? MovementType, string? CaseMaterial, string? StrapMaterial, string? DialColor,
    decimal? CaseDiameterMm, string? WaterResistance, string? GlassType, Gender? Gender);
}
