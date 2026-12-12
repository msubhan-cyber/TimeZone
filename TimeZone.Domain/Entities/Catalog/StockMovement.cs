using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Catalog;

public class StockMovement : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    public StockMovementType MovementType { get; set; }
    public int QuantityChange { get; set; }   // + in, - out
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}