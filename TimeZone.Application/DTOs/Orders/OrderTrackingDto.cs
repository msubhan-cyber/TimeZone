using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Orders;

public record OrderStatusStepDto(OrderStatus Status, string? Remarks, DateTime ChangedAt);

public record OrderTrackingDto(
    int OrderId,
    string OrderNumber,
    OrderStatus CurrentStatus,
    IReadOnlyList<OrderStatusStepDto> History,
    ShipmentDto? Shipment);