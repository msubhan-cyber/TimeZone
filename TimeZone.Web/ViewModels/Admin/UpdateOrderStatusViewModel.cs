using System.ComponentModel.DataAnnotations;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.ViewModels.Admin;

public class UpdateOrderStatusViewModel
{
    public int OrderId { get; set; }

    [Display(Name = "New status")]
    public OrderStatus NewStatus { get; set; }

    [StringLength(250)]
    [Display(Name = "Remarks")]
    public string? Remarks { get; set; }
}