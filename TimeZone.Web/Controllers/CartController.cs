using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var cart = await _cartService.GetCartAsync(User.GetUserId(), ct);
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null, CancellationToken ct = default)
    {
        var result = await _cartService.AddItemAsync(User.GetUserId(), productId, quantity, ct);

        if (result.Succeeded)
            TempData["Success"] = "Item added to your cart.";
        else
            TempData["Error"] = result.Error;

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity, CancellationToken ct)
    {
        var result = await _cartService.UpdateQuantityAsync(User.GetUserId(), cartItemId, quantity, ct);

        if (result.Succeeded)
            TempData["Success"] = "Cart updated.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId, CancellationToken ct)
    {
        var result = await _cartService.RemoveItemAsync(User.GetUserId(), cartItemId, ct);

        if (result.Succeeded)
            TempData["Success"] = "Item removed from your cart.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear(CancellationToken ct)
    {
        await _cartService.ClearAsync(User.GetUserId(), ct);
        TempData["Success"] = "Your cart is now empty.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Count(CancellationToken ct)
    {
        var count = await _cartService.GetItemCountAsync(User.GetUserId(), ct);
        return Json(new { count });
    }
}