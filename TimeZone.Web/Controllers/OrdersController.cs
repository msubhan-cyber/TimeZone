using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Orders;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var orders = await _orderService.GetMyOrdersAsync(User.GetUserId(), ct);
        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var order = await _orderService.GetMyOrderAsync(User.GetUserId(), id, ct);
        if (order is null)
            return NotFound();

        return View(new OrderDetailsViewModel { Order = order });
    }

    [HttpGet]
    public async Task<IActionResult> Track(int id, CancellationToken ct)
    {
        var tracking = await _orderService.TrackAsync(User.GetUserId(), id, ct);
        if (tracking is null)
            return NotFound();

        return View(new TrackOrderViewModel { Tracking = tracking });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var result = await _orderService.CancelMyOrderAsync(User.GetUserId(), id, ct);

        if (result.Succeeded)
            TempData["Success"] = "Your order has been cancelled.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RetryPayment(int id, [Bind(Prefix = "Payment")] RetryPaymentViewModel payment, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Distinct());
            return RedirectToAction(nameof(Details), new { id });
        }

        var result = await _orderService.RetryPaymentAsync(User.GetUserId(), id, payment.ToDto(), ct);

        if (result.Succeeded)
            TempData["Success"] = "Payment successful. Your order has been confirmed.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id });
    }
}