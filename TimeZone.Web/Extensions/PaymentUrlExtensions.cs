using TimeZone.Application.DTOs.Payments;

namespace TimeZone.Web.Extensions;

public static class PaymentUrlExtensions
{
    public static PaymentUrlsDto PaymentUrls(this HttpRequest request)
    {
        var baseUrl = $"{request.Scheme}://{request.Host}";
        return new PaymentUrlsDto($"{baseUrl}/Checkout/PaymentReturn", $"{baseUrl}/Checkout/PaymentCancelled");
    }
}