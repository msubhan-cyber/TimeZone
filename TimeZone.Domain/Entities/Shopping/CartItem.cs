using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Domain.Entities.Shopping;

public class CartItem : BaseEntity
{
    public int CartId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
}