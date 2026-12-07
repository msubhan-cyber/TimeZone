using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Identity;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Shopping;

public class Review : BaseEntity
{
    public int ProductId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int OrderItemId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModeratedAt { get; set; }

    public Product Product { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}