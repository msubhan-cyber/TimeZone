using TimeZone.Domain.Common;

namespace TimeZone.Domain.Entities.Orders;

public class Shipment : BaseEntity
{
    public int OrderId { get; set; }

    public string CourierName { get; set; } = string.Empty;
    public string? TrackingNumber { get; set; }

    public DateTime ShippedAt { get; set; } = DateTime.UtcNow;

    public DateOnly? EstimatedDeliveryDate { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public Order Order { get; set; } = null!;
}