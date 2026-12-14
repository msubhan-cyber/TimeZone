using TimeZone.Application.DTOs.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.ViewModels.Admin;

public class AdminOrderDetailsViewModel
{
    public OrderDetailsDto Order { get; set; } = null!;
    public UpdateOrderStatusViewModel StatusForm { get; set; } = new();
    public ShipOrderViewModel ShipForm { get; set; } = new();

    public IReadOnlyList<OrderStatus> AllowedStatuses => Order.Status switch
    {
        OrderStatus.Pending => new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
        OrderStatus.Confirmed => new[] { OrderStatus.Processing, OrderStatus.Cancelled },
        OrderStatus.Processing => new[] { OrderStatus.Cancelled },
        _ => Array.Empty<OrderStatus>()
    };

    public bool CanShip => Order.Shipment is null && Order.Status is OrderStatus.Confirmed or OrderStatus.Processing;

    public bool CanMarkDelivered => Order.Status == OrderStatus.Shipped;

    public bool CanMarkCodPaid => Order.PaymentMethod == PaymentMethod.COD
        && Order.Status != OrderStatus.Cancelled
        && Order.Payments.Any(p => p.Status == PaymentStatus.Pending);
}