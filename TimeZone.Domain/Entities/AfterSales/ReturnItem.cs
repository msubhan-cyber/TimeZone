using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Domain.Entities.AfterSales;

public class ReturnItem : BaseEntity
{
    public int ReturnRequestId { get; set; }
    public int OrderItemId { get; set; }

    public int Quantity { get; set; }

    public ReturnRequest ReturnRequest { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}