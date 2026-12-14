using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Domain.Enums;
using TimeZone.Web.ViewModels.Admin;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class OrdersController : Controller
{
    private const int PageSize = 10;
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(OrderStatus? status, string? search, int page = 1, CancellationToken ct = default)
    {
        if (page < 1)
            page = 1;

        var orders = await _orderService.GetOrdersAsync(status, search, page, PageSize, ct);

        ViewBag.Status = status;
        ViewBag.Search = search;

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var order = await _orderService.GetOrderAsync(id, ct);
        if (order is null)
            return NotFound();

        var model = new AdminOrderDetailsViewModel
        {
            Order = order,
            StatusForm = new UpdateOrderStatusViewModel { OrderId = order.Id },
            ShipForm = new ShipOrderViewModel
            {
                OrderId = order.Id,
                EstimatedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3))
            }
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus([Bind(Prefix = "StatusForm")] UpdateOrderStatusViewModel form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Details), new { id = form.OrderId });
        }

        var result = await _orderService.UpdateStatusAsync(form.OrderId, form.NewStatus, form.Remarks, ct);
        SetMessage(result.Succeeded, $"Order status changed to {form.NewStatus}.", result.Error);

        return RedirectToAction(nameof(Details), new { id = form.OrderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ship([Bind(Prefix = "ShipForm")] ShipOrderViewModel form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Details), new { id = form.OrderId });
        }

        var result = await _orderService.ShipAsync(form.ToDto(), ct);
        SetMessage(result.Succeeded, "Order marked as shipped.", result.Error);

        return RedirectToAction(nameof(Details), new { id = form.OrderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkDelivered(int id, CancellationToken ct)
    {
        var result = await _orderService.MarkDeliveredAsync(id, ct);
        SetMessage(result.Succeeded, "Order marked as delivered. Warranties have been issued.", result.Error);

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkCodPaid(int id, CancellationToken ct)
    {
        var result = await _orderService.MarkCodPaidAsync(id, ct);
        SetMessage(result.Succeeded, "Cash payment recorded.", result.Error);

        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetMessage(bool succeeded, string success, string? error)
    {
        if (succeeded)
            TempData["Success"] = success;
        else
            TempData["Error"] = error ?? "Something went wrong.";
    }

    private string FirstError()
        => ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
           ?? "Please check the form.";
}