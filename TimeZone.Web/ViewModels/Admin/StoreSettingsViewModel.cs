using System.ComponentModel.DataAnnotations;

namespace TimeZone.Web.ViewModels.Admin;

public class StoreSettingsViewModel
{
    [Display(Name = "Delivery charge (Rs.)")]
    [Range(0, 100000, ErrorMessage = "Delivery charge must be between 0 and 100,000.")]
    public decimal DeliveryCharge { get; set; }

    [Display(Name = "Return period (days)")]
    [Range(0, 365, ErrorMessage = "Return period must be between 0 and 365 days.")]
    public int ReturnPeriodDays { get; set; }

    [Display(Name = "Default low stock threshold")]
    [Range(0, 1000, ErrorMessage = "Threshold must be between 0 and 1,000.")]
    public int DefaultLowStockThreshold { get; set; }
}
