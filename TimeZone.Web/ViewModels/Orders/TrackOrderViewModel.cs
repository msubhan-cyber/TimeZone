using TimeZone.Application.DTOs.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.ViewModels.Orders;

public class TrackOrderViewModel
{
    public static readonly OrderStatus[] Steps =
    {
        OrderStatus.Pending,
        OrderStatus.Confirmed,
        OrderStatus.Processing,
        OrderStatus.Shipped,
        OrderStatus.Delivered
    };

    public OrderTrackingDto Tracking { get; set; } = null!;

    public bool IsStopped => Tracking.CurrentStatus is OrderStatus.Cancelled or OrderStatus.Returned;

    public int CurrentStepIndex => Array.IndexOf(Steps, Tracking.CurrentStatus);

    public bool IsReached(OrderStatus step) => !IsStopped && Array.IndexOf(Steps, step) <= CurrentStepIndex;

    public DateTime? ReachedAt(OrderStatus step)
        => Tracking.History.LastOrDefault(h => h.Status == step)?.ChangedAt;
}