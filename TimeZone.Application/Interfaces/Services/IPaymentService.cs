using TimeZone.Application.DTOs.Payments;

namespace TimeZone.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<PaymentResultDto> ProcessAsync(PaymentRequestDto request, CancellationToken ct = default);
}