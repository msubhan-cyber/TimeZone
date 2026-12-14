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
}

public record PlaceOrderResultDto(int OrderId, string OrderNumber, string? PaymentUrl, string Message);