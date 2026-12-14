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