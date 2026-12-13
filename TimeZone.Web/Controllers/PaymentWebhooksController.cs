using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Controllers;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
[Route("payments/safepay")]
public class PaymentWebhooksController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IOrderService _orderService;
    private readonly ILogger<PaymentWebhooksController> _logger;

    public PaymentWebhooksController(IPaymentService paymentService, IOrderService orderService, ILogger<PaymentWebhooksController> logger)
    {
        _paymentService = paymentService;
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(ct);

        var webhook = _paymentService.ReadWebhook(rawBody, Request.Headers["X-SFPY-SIGNATURE"].FirstOrDefault());
        if (webhook is null)
            return BadRequest();

        if (webhook.EventType is not null && webhook.EventType.Contains("failed", StringComparison.OrdinalIgnoreCase))
            return Ok();

        var result = await _orderService.ConfirmPaymentByTrackerAsync(webhook.TrackerToken, ct);
        if (!result.Succeeded)
            _logger.LogWarning("Safepay webhook for {Tracker}: {Error}", webhook.TrackerToken, result.Error);

        return Ok();
    }
}