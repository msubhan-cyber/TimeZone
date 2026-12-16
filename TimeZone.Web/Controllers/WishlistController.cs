
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();

        var items = await _wishlistService.GetAsync(userId);

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId)
    {
        var userId = User.GetUserId();

        var result = await _wishlistService.AddAsync(userId, productId);

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error ?? "Unable to add product to wishlist.";
        }
        else
        {
            TempData["Success"] = "Product added to wishlist.";
        }

        return RedirectToAction("Details", "Products", new { id = productId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int productId)
    {
        var userId = User.GetUserId();

        var result = await _wishlistService.RemoveAsync(userId, productId);

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error ?? "Unable to remove product from wishlist.";
        }
        else
        {
            TempData["Success"] = "Product removed from wishlist.";
        }

        return RedirectToAction(nameof(Index));
    }
}
