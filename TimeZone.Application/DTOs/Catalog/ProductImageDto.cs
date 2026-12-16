
namespace TimeZone.Application.DTOs.Catalog;

public record ProductImageDto(
    int Id,
    string ImageUrl,
    bool IsPrimary,
    int SortOrder);
