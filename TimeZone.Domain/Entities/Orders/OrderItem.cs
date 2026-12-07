using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Domain.Entities.Orders;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;

    public Review? Review { get; set; }
    public Warranty? Warranty { get; set; }

    public ICollection<ReturnItem> ReturnItems { get; set; } = new List<ReturnItem>();
}