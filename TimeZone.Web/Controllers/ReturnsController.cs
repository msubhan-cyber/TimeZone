using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Returns;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class ReturnsController : Controller
{
    private readonly IReturnService _returnService;
    private readonly IOrderService _orderService;

    public ReturnsController(IReturnService returnService, IOrderService orderService)
    {
        _returnService = returnService;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var returns = await _returnService.GetMyReturnsAsync(User.GetUserId(), ct);
        return View(returns);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var request = await _returnService.GetMyReturnAsync(User.GetUserId(), id, ct);
        if (request is null)
            return NotFound();

        return View(request);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int orderId, CancellationToken ct)
    {
        var order = await _orderService.GetMyOrderAsync(User.GetUserId(), orderId, ct);
        if (order is null)
            return NotFound();

        if (!order.CanReturn)
        {
            TempData["Error"] = "This order cannot be returned.";
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }

        var model = new CreateReturnViewModel
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Items = order.Items
                .Where(i => i.ReturnableQuantity > 0)
                .Select(i => new ReturnLineViewModel
                {
                    OrderItemId = i.Id,
                    ProductName = i.ProductName,
                    ImageUrl = i.ImageUrl,
                    UnitPrice = i.UnitPrice,
                    MaxQuantity = i.ReturnableQuantity,
                    Quantity = 0
                })
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReturnViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _returnService.CreateAsync(User.GetUserId(), model.ToDto(), ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not submit your return request.");
            return View(model);
        }

        TempData["Success"] = $"Return request {result.Value} submitted. We will review it soon.";
        return RedirectToAction(nameof(Index));
    }
}