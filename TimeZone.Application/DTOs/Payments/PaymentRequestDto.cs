namespace TimeZone.Application.DTOs.Payments;

public class PaymentRequestDto
{
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string CardHolderName { get; set; } = string.Empty;
    public string CardNumber { get; set; } = string.Empty;
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    public string Cvv { get; set; } = string.Empty;
}