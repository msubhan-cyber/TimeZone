using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Warranties;

public record WarrantyDto(
    int Id,
    string WarrantyNumber,
    int OrderItemId,
    string OrderNumber,
    string ProductName,
    string PolicyName,
    string Coverage,
    string? Terms,
    DateOnly StartDate,
    DateOnly EndDate,
    WarrantyStatus Status);