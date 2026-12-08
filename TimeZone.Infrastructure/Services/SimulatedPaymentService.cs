using TimeZone.Application.DTOs.Payments;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class SimulatedPaymentService : IPaymentService
{
    public async Task<PaymentResultDto> ProcessAsync(PaymentRequestDto request, CancellationToken ct = default)
    {
        await Task.Delay(500, ct);

        var digits = new string(request.CardNumber.Where(char.IsDigit).ToArray());

        if (request.Amount <= 0)
            return Fail("Invalid payment amount.");

        if (digits.Length is < 13 or > 19)
            return Fail("Invalid card number.");

        if (string.IsNullOrWhiteSpace(request.CardHolderName))
            return Fail("Card holder name is required.");

        if (request.Cvv.Length is < 3 or > 4 || !request.Cvv.All(char.IsDigit))
            return Fail("Invalid CVV.");

        var now = DateTime.UtcNow;
        if (request.ExpiryMonth is < 1 or > 12
            || request.ExpiryYear < now.Year
            || (request.ExpiryYear == now.Year && request.ExpiryMonth < now.Month))
            return Fail("The card has expired.");

        if (digits.EndsWith("0000"))
            return Fail("The payment was declined by the bank.");

        return new PaymentResultDto
        {
            Succeeded = true,
            TransactionRef = $"TXN-{now:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
            Message = "Payment successful."
        };
    }

    private static PaymentResultDto Fail(string message) => new()
    {
        Succeeded = false,
        Message = message
    };
}