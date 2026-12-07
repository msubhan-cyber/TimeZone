using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Identity;

namespace TimeZone.Domain.Entities.Shopping;

public class WishlistItem : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int ProductId { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}