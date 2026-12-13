using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Checkout;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class CheckoutController : Controller
{
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;

    public CheckoutController(ICartService cartService, IOrderService orderService)
    {
        _cartService = cartService;
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cart = await _cartService.GetCartAsync(User.GetUserId(), ct);

        if (cart.IsEmpty)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        if (cart.HasStockIssues)
        {
            TempData["Error"] = "Please update the items that are out of stock before checkout.";
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { Cart = cart });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model, CancellationToken ct)
    {
        var userId = User.GetUserId();

        if (!ModelState.IsValid)
        {
            model.Cart = await _cartService.GetCartAsync(userId, ct);
            if (model.Cart.IsEmpty)
                return RedirectToAction("Index", "Cart");

            return View(model);
        }

        var result = await _orderService.PlaceOrderAsync(userId, model.ToDto(), Request.PaymentUrls(), ct);

        if (!result.Succeeded || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Something went wrong. Please try again.");
            model.Cart = await _cartService.GetCartAsync(userId, ct);
            if (model.Cart.IsEmpty)
                return RedirectToAction("Index", "Cart");

            return View(model);
        }

        var placed = result.Value;

        if (placed.PaymentUrl is not null)
            return Redirect(placed.PaymentUrl);

        TempData[placed.Message.Contains("could not", StringComparison.OrdinalIgnoreCase) ? "Warning" : "Success"] = placed.Message;
        return RedirectToAction(nameof(Confirmation), new { id = placed.OrderId });
    }

    [HttpGet]
    public async Task<IActionResult> PaymentReturn(int id, CancellationToken ct)
    {
        var result = await _orderService.ConfirmMyOrderPaymentAsync(User.GetUserId(), id, ct);

        if (result.Succeeded)
            TempData["Success"] = "Payment successful. Your order has been confirmed.";
        else
            TempData["Warning"] = $"{result.Error} If you have paid, your order will be confirmed in a moment.";

        return RedirectToAction(nameof(Confirmation), new { id });
    }

    [HttpGet]
    public IActionResult PaymentCancelled(int id)
    {
        TempData["Warning"] = "Payment was cancelled. Your order is saved, you can pay from this page.";
        return RedirectToAction("Details", "Orders", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id, CancellationToken ct)
    {
        var order = await _orderService.GetMyOrderAsync(User.GetUserId(), id, ct);
        if (order is null)
            return NotFound();

        return View(order);
    }
}