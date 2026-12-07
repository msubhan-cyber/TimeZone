using TimeZone.Domain.Common;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.AfterSales;

public class ReturnRequest : BaseEntity
{
    public string ReturnNumber { get; set; } = string.Empty;

    public int OrderId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public ReturnStatus Status { get; set; } = ReturnStatus.Requested;

    public decimal? RefundAmount { get; set; }
    public RefundStatus RefundStatus { get; set; } = RefundStatus.NotApplicable;

    public string? AdminRemarks { get; set; }

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }

    public Order Order { get; set; } = null!;

    public ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
}