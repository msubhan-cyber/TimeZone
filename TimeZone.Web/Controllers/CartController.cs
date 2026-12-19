using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Carts;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private bool IsGuest => User.Identity?.IsAuthenticated != true;

    private bool IsCustomer => User.IsInRole(RoleNames.Customer);

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (IsGuest)
            return View(await _cartService.GetGuestCartAsync(GuestCartCookie.Read(HttpContext), ct));

        if (!IsCustomer)
            return Forbid();

        await MergeGuestCartAsync(ct);
        var cart = await _cartService.GetCartAsync(User.GetUserId(), ct);
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, string? returnUrl = null, CancellationToken ct = default)
    {
        if (!IsGuest && !IsCustomer)
            return Forbid();

        var result = IsGuest
            ? await AddGuestItemAsync(productId, quantity, ct)
            : await _cartService.AddItemAsync(User.GetUserId(), productId, quantity, ct);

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
        if (!IsGuest && !IsCustomer)
            return Forbid();

        var result = IsGuest
            ? await UpdateGuestItemAsync(cartItemId, quantity, ct)
            : await _cartService.UpdateQuantityAsync(User.GetUserId(), cartItemId, quantity, ct);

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
        if (!IsGuest && !IsCustomer)
            return Forbid();

        if (IsGuest)
        {
            var lines = GuestCartCookie.Read(HttpContext);
            GuestCartCookie.Write(HttpContext, lines.Where(l => l.ProductId != cartItemId));
            TempData["Success"] = "Item removed from your cart.";
            return RedirectToAction(nameof(Index));
        }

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
        if (!IsGuest && !IsCustomer)
            return Forbid();

        if (IsGuest)
            GuestCartCookie.Clear(HttpContext);
        else
            await _cartService.ClearAsync(User.GetUserId(), ct);

        TempData["Success"] = "Your cart is now empty.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Count(CancellationToken ct)
    {
        if (IsGuest)
            return Json(new { count = GuestCartCookie.Count(HttpContext) });

        if (!IsCustomer)
            return Json(new { count = 0 });

        var count = await _cartService.GetItemCountAsync(User.GetUserId(), ct);
        return Json(new { count });
    }

    private async Task<Result> AddGuestItemAsync(int productId, int quantity, CancellationToken ct)
    {
        if (quantity < 1)
            return Result.Failure("Quantity must be at least 1.");

        var lines = GuestCartCookie.Read(HttpContext);
        var existing = lines.FirstOrDefault(l => l.ProductId == productId);
        var newQuantity = (existing?.Quantity ?? 0) + quantity;

        var check = await _cartService.CheckGuestQuantityAsync(productId, newQuantity, ct);
        if (!check.Succeeded)
            return check;

        lines.RemoveAll(l => l.ProductId == productId);
        lines.Add(new GuestCartLine(productId, newQuantity));
        GuestCartCookie.Write(HttpContext, lines);

        return check;
    }

    private async Task<Result> UpdateGuestItemAsync(int productId, int quantity, CancellationToken ct)
    {
        var lines = GuestCartCookie.Read(HttpContext);

        if (!lines.Any(l => l.ProductId == productId))
            return Result.Failure("This item is not in your cart.");

        if (quantity < 1)
        {
            GuestCartCookie.Write(HttpContext, lines.Where(l => l.ProductId != productId));
            return Result.Success();
        }

        var check = await _cartService.CheckGuestQuantityAsync(productId, quantity, ct);
        if (!check.Succeeded)
            return check;

        GuestCartCookie.Write(HttpContext, lines.Select(l => l.ProductId == productId ? new GuestCartLine(productId, quantity) : l));
        return check;
    }

    private async Task MergeGuestCartAsync(CancellationToken ct)
    {
        var lines = GuestCartCookie.Read(HttpContext);
        if (lines.Count == 0)
            return;

        await _cartService.MergeGuestCartAsync(User.GetUserId(), lines, ct);
        GuestCartCookie.Clear(HttpContext);
    }
}
