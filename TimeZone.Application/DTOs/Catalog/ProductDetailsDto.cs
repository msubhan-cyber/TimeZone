
using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Catalog;

public record ProductDetailDto(
    int Id,
    string Name,
    string SKU,
    ProductType ProductType,
    string? Description,
    int CategoryId,
    string CategoryName,
    int BrandId,
    string BrandName,
    decimal Price,
    decimal? DiscountPrice,
    int StockQuantity,
    int? WarrantyPolicyId,
    IReadOnlyList<string> ImageUrls,
    string? MovementType,
    string? CaseMaterial,
    string? StrapMaterial,
    string? DialColor,
    decimal? CaseDiameterMm,
    string? WaterResistance,
    string? GlassType,
    Gender? Gender,
    bool IsActive,
    IReadOnlyList<ProductImageDto> Images);
