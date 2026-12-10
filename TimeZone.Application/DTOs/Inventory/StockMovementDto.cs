using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Inventory;

public record StockMovementDto(
    int Id,
    StockMovementType MovementType,
    int QuantityChange,
    string? Note,
    int? OrderId,
    DateTime CreatedAt);