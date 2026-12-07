using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.AfterSales;

public class Warranty : BaseEntity
{
    public string WarrantyNumber { get; set; } = string.Empty;

    public int OrderItemId { get; set; }
    public int WarrantyPolicyId { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public WarrantyStatus Status { get; set; } = WarrantyStatus.Active;

    public OrderItem OrderItem { get; set; } = null!;
    public WarrantyPolicy WarrantyPolicy { get; set; } = null!;
}