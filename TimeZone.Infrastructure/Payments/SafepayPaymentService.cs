using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Payments;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Payments;

public class SafepayPaymentService : IPaymentService
{
    private const string SecretHeader = "X-SFPY-MERCHANT-SECRET";

    private readonly HttpClient _http;
    private readonly SafepayOptions _options;
    private readonly ILogger<SafepayPaymentService> _logger;

    public SafepayPaymentService(HttpClient http, IOptions<SafepayOptions> options, ILogger<SafepayPaymentService> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<PaymentSessionDto>> CreateSessionAsync(PaymentSessionRequestDto request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey) || string.IsNullOrWhiteSpace(_options.SecretKey))
            return Result.Failure<PaymentSessionDto>("Safepay keys are not configured.");

        try
        {
            var trackerBody = new
            {
                merchant_api_key = _options.ApiKey,
                intent = "CYBERSOURCE",
                mode = "payment",
                currency = "PKR",
                amount = (long)Math.Round(request.Amount * 100m),
                metadata = new
                {
                    source = "hosted",
                    order_id = request.OrderNumber
                }
            };

            using var trackerResponse = await SendAsync(HttpMethod.Post, "/order/payments/v3/", trackerBody, ct);
            var trackerJson = await ReadJsonAsync(trackerResponse, ct);
            if (trackerJson is null)
                return Result.Failure<PaymentSessionDto>("Safepay could not create the payment.");

            var tracker = trackerJson.Value.GetProperty("data").GetProperty("tracker").GetProperty("token").GetString();
            if (string.IsNullOrWhiteSpace(tracker))
                return Result.Failure<PaymentSessionDto>("Safepay did not return a tracker.");

            using var tokenResponse = await SendAsync(HttpMethod.Post, "/client/passport/v1/token", null, ct);
            var tokenJson = await ReadJsonAsync(tokenResponse, ct);
            if (tokenJson is null)
                return Result.Failure<PaymentSessionDto>("Safepay could not create the checkout token.");

            var tbt = tokenJson.Value.GetProperty("data").GetString();
            if (string.IsNullOrWhiteSpace(tbt))
                return Result.Failure<PaymentSessionDto>("Safepay did not return a checkout token.");

            var query = new Dictionary<string, string>
            {
                ["environment"] = _options.Environment,
                ["tracker"] = tracker,
                ["tbt"] = tbt,
                ["source"] = "hosted",
                ["order_id"] = request.OrderNumber,
                ["redirect_url"] = request.RedirectUrl,
                ["cancel_url"] = request.CancelUrl
            };

            var queryString = string.Join("&", query.Select(q => $"{q.Key}={Uri.EscapeDataString(q.Value)}"));
            var checkoutUrl = $"{_options.CheckoutBaseUrl.TrimEnd('/')}/embedded/?{queryString}";

            return Result.Success(new PaymentSessionDto(tracker, checkoutUrl));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            _logger.LogError(ex, "Safepay session creation failed for order {OrderNumber}", request.OrderNumber);
            return Result.Failure<PaymentSessionDto>("Could not connect to Safepay. Please try again.");
        }
    }

    public async Task<Result<bool>> IsPaidAsync(string trackerToken, CancellationToken ct = default)
    {
        try
        {
            using var response = await SendAsync(HttpMethod.Get, $"/reporter/api/v1/payments/{Uri.EscapeDataString(trackerToken)}", null, ct);
            var json = await ReadJsonAsync(response, ct);
            if (json is null)
                return Result.Failure<bool>("Could not check the payment with Safepay.");

            var data = json.Value.GetProperty("data");

            string? state = null;
            if (data.TryGetProperty("state", out var directState))
                state = directState.GetString();
            else if (data.TryGetProperty("tracker", out var tracker) && tracker.TryGetProperty("state", out var trackerState))
                state = trackerState.GetString();

            if (state is null)
            {
                _logger.LogError("Safepay tracker {Tracker} response had no state.", trackerToken);
                return Result.Failure<bool>("Could not check the payment with Safepay.");
            }

            return Result.Success(string.Equals(state, "TRACKER_ENDED", StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            _logger.LogError(ex, "Safepay payment check failed for tracker {Tracker}", trackerToken);
            return Result.Failure<bool>("Could not check the payment with Safepay.");
        }
    }

    public PaymentWebhookDto? ReadWebhook(string rawBody, string? signature)
    {
        if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(_options.WebhookSecret))
            return null;

        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_options.WebhookSecret));
        var expected = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(rawBody))).ToLowerInvariant();

        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(signature.Trim().ToLowerInvariant())))
        {
            _logger.LogWarning("Safepay webhook signature did not match.");
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(rawBody);
            var tracker = FindTracker(document.RootElement);
            if (tracker is null)
                return null;

            var eventType = FindString(document.RootElement, "type");
            return new PaymentWebhookDto(eventType, tracker);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        var request = new HttpRequestMessage(method, $"{_options.ApiBaseUrl.TrimEnd('/')}{path}");
        request.Headers.Add(SecretHeader, _options.SecretKey);

        if (body is not null)
            request.Content = JsonContent.Create(body);

        return await _http.SendAsync(request, ct);
    }

    private async Task<JsonElement?> ReadJsonAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var content = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Safepay returned {StatusCode}: {Content}", (int)response.StatusCode, content);
            return null;
        }

        using var document = JsonDocument.Parse(content);
        return document.RootElement.Clone();
    }

    private static string? FindTracker(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.String:
                var value = element.GetString();
                return value is not null && value.StartsWith("track_", StringComparison.Ordinal) ? value : null;
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    var found = FindTracker(property.Value);
                    if (found is not null)
                        return found;
                }
                return null;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    var found = FindTracker(item);
                    if (found is not null)
                        return found;
                }
                return null;
            default:
                return null;
        }
    }

    private static string? FindString(JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var property in element.EnumerateObject())
        {
            if (property.NameEquals(name) && property.Value.ValueKind == JsonValueKind.String)
                return property.Value.GetString();

            var nested = FindString(property.Value, name);
            if (nested is not null)
                return nested;
        }

        return null;
    }
}