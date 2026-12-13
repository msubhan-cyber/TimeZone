using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Payments;

namespace TimeZone.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<Result<PaymentSessionDto>> CreateSessionAsync(PaymentSessionRequestDto request, CancellationToken ct = default);
    Task<Result<bool>> IsPaidAsync(string trackerToken, CancellationToken ct = default);
    PaymentWebhookDto? ReadWebhook(string rawBody, string? signature);
}