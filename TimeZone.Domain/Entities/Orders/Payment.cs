using TimeZone.Domain.Common;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Orders;

public class Payment : BaseEntity
{
    public int OrderId { get; set; }

    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public string? TransactionRef { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Order Order { get; set; } = null!;
}