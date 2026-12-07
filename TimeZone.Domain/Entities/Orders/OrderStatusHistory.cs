using TimeZone.Domain.Common;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Orders;

public class OrderStatusHistory : BaseEntity
{
    public int OrderId { get; set; }

    public OrderStatus Status { get; set; }
    public string? Remarks { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public Order Order { get; set; } = null!;
}