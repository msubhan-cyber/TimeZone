namespace TimeZone.Application.DTOs.Payments;

public class PaymentResultDto
{
    public bool Succeeded { get; set; }
    public string? TransactionRef { get; set; }
    public string Message { get; set; } = string.Empty;
}