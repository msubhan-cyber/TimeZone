using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Identity;

namespace TimeZone.Domain.Entities.Shopping;

public class Cart : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}