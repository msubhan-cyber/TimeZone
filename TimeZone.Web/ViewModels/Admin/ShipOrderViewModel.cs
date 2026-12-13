using System.ComponentModel.DataAnnotations;
using TimeZone.Application.DTOs.Orders;

namespace TimeZone.Web.ViewModels.Admin;

public class ShipOrderViewModel
{
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Please enter the courier name.")]
    [StringLength(100)]
    [Display(Name = "Courier")]
    public string CourierName { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Tracking number")]
    public string? TrackingNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Expected delivery")]
    public DateOnly? EstimatedDeliveryDate { get; set; }

    public ShipmentDto ToDto() => new()
    {
        OrderId = OrderId,
        CourierName = CourierName,
        TrackingNumber = TrackingNumber,
        EstimatedDeliveryDate = EstimatedDeliveryDate
    };
}