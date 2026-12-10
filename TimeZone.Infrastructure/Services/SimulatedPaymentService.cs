using TimeZone.Application.DTOs.Payments;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class SimulatedPaymentService : IPaymentService
{
    public Task<PaymentResultDto> ProcessAsync(PaymentRequestDto request, CancellationToken ct = default)
        => throw new NotImplementedException();
}