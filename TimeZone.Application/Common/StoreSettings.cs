namespace TimeZone.Application.Common;

public class StoreSettings
{
    public const string SectionName = "StoreSettings";

    public int ReturnPeriodDays { get; set; } = 7;
    public decimal DeliveryCharge { get; set; } = 250m;
    public int DefaultLowStockThreshold { get; set; } = 5;
}