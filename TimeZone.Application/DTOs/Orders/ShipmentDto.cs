namespace TimeZone.Application.DTOs.Orders;

public class ShipmentDto
{
    public int OrderId { get; set; }
    public string CourierName { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }
    public DateOnly? EstimatedDeliveryDate { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
}