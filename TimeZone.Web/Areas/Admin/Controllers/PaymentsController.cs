using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class PaymentsController : Controller
{
    private readonly IOrderService _orderService;

    public PaymentsController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index(PaymentStatus? status, PaymentMethod? method, string? search, int page = 1, CancellationToken ct = default)
    {
        const int pageSize = 20;

        var payments = await _orderService.GetPaymentsAsync(status, method, search, page, pageSize, ct);

        ViewBag.Stats = await _orderService.GetPaymentStatsAsync(ct);
        ViewBag.Status = status;
        ViewBag.Method = method;
        ViewBag.Search = search;

        return View(payments);
    }
}
