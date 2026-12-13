using TimeZone.Domain.Enums;

namespace TimeZone.Web.Extensions;

public static class OrderDisplayExtensions
{
    public static string BadgeClass(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "bg-secondary",
        OrderStatus.Confirmed => "bg-primary",
        OrderStatus.Processing => "bg-info text-dark",
        OrderStatus.Shipped => "bg-warning text-dark",
        OrderStatus.Delivered => "bg-success",
        OrderStatus.Cancelled => "bg-danger",
        OrderStatus.Returned => "bg-dark",
        _ => "bg-secondary"
    };

    public static string BadgeClass(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "bg-secondary",
        PaymentStatus.Paid => "bg-success",
        PaymentStatus.Failed => "bg-danger",
        PaymentStatus.Refunded => "bg-dark",
        _ => "bg-secondary"
    };

    public static string BadgeClass(this ReturnStatus status) => status switch
    {
        ReturnStatus.Requested => "bg-secondary",
        ReturnStatus.Approved => "bg-primary",
        ReturnStatus.Rejected => "bg-danger",
        ReturnStatus.Received => "bg-info text-dark",
        ReturnStatus.Refunded => "bg-success",
        _ => "bg-secondary"
    };

    public static string BadgeClass(this WarrantyStatus status) => status switch
    {
        WarrantyStatus.Active => "bg-success",
        WarrantyStatus.Expired => "bg-secondary",
        WarrantyStatus.Void => "bg-danger",
        _ => "bg-secondary"
    };

    public static string BadgeClass(this ReviewStatus status) => status switch
    {
        ReviewStatus.Pending => "bg-secondary",
        ReviewStatus.Approved => "bg-success",
        ReviewStatus.Rejected => "bg-danger",
        _ => "bg-secondary"
    };

    public static string ToRupees(this decimal amount) => $"Rs. {amount:N0}";

    public static string ToDisplay(this DateTime utc) => utc.ToLocalTime().ToString("dd MMM yyyy, hh:mm tt");

    public static string PaymentLabel(this PaymentMethod method)
        => method == PaymentMethod.COD ? "Cash on Delivery" : "Online (Card)";
}