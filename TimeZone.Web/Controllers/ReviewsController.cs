using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Reviews;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviewService;
    private readonly IOrderService _orderService;

    public ReviewsController(IReviewService reviewService, IOrderService orderService)
    {
        _reviewService = reviewService;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var reviews = await _reviewService.GetMyReviewsAsync(User.GetUserId(), ct);
        return View(reviews);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int orderId, int orderItemId, CancellationToken ct)
    {
        var model = new CreateReviewViewModel { OrderId = orderId, OrderItemId = orderItemId };
        var error = await FillProductAsync(model, ct);

        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReviewViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillProductAsync(model, ct);
            return View(model);
        }

        var result = await _reviewService.CreateAsync(User.GetUserId(), model.ToDto(), ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not save your review.");
            await FillProductAsync(model, ct);
            return View(model);
        }

        TempData["Success"] = "Thank you! Your review will appear after it is approved.";
        return RedirectToAction("Details", "Orders", new { id = model.OrderId });
    }

    private async Task<string?> FillProductAsync(CreateReviewViewModel model, CancellationToken ct)
    {
        var order = await _orderService.GetMyOrderAsync(User.GetUserId(), model.OrderId, ct);
        var item = order?.Items.FirstOrDefault(i => i.Id == model.OrderItemId);

        if (order is null || item is null)
            return "Order item not found.";

        model.ProductName = item.ProductName;
        model.ImageUrl = item.ImageUrl;
        model.OrderNumber = order.OrderNumber;

        return item.CanReview ? null : "This product cannot be reviewed.";
    }
}