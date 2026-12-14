namespace TimeZone.Infrastructure.Payments;

public class SafepayOptions
{
    public const string SectionName = "Safepay";

    public string Environment { get; set; } = "sandbox";
    public string ApiBaseUrl { get; set; } = "https://sandbox.api.getsafepay.com";
    public string CheckoutBaseUrl { get; set; } = "https://sandbox.api.getsafepay.com";
    public string ApiKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
}