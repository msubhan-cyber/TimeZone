using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Payments;

public record PaymentUrlsDto(string ReturnUrlBase, string CancelUrlBase);

public record PaymentSessionRequestDto(
    int OrderId,
    string OrderNumber,
    decimal Amount,
    string RedirectUrl,
    string CancelUrl);

public record PaymentSessionDto(string TrackerToken, string CheckoutUrl);

public record PaymentWebhookDto(string? EventType, string TrackerToken);

public record PaymentListItemDto(
    int Id,
    int OrderId,
    string OrderNumber,
    string CustomerName,
    string? CustomerEmail,
    PaymentMethod Method,
    decimal Amount,
    PaymentStatus Status,
    string? TransactionRef,
    DateTime CreatedAt,
    DateTime? PaidAt);

public record PaymentStatsDto(decimal TotalPaid, int PaidCount, int PendingCount, int FailedCount);
