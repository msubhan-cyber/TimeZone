using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Orders;

public class CheckoutDto
{
    public string ShipName { get; set; } = string.Empty;
    public string ShipPhone { get; set; } = string.Empty;
    public string ShipAddress { get; set; } = string.Empty;
    public string ShipCity { get; set; } = string.Empty;
    public string? ShipPostalCode { get; set; }

    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.COD;

    public string? CardHolderName { get; set; }
    public string? CardNumber { get; set; }
    public int? ExpiryMonth { get; set; }
    public int? ExpiryYear { get; set; }
    public string? Cvv { get; set; }
}

public record PlaceOrderResultDto(int OrderId, string OrderNumber, bool PaymentSucceeded, string Message);