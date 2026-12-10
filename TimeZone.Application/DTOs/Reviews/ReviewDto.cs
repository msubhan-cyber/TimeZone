using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Reviews;

public record ReviewDto(
    int Id,
    int ProductId,
    string ProductName,
    string CustomerName,
    byte Rating,
    string? Comment,
    ReviewStatus Status,
    DateTime CreatedAt);