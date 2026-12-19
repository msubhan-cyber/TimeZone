using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.ViewComponents;

public class CartCountViewComponent : ViewComponent
{
    private readonly ICartService _cartService;

    public CartCountViewComponent(ICartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
            return View(GuestCartCookie.Count(HttpContext));

        if (!HttpContext.User.IsInRole(RoleNames.Customer))
            return Content(string.Empty);

        var userId = HttpContext.User.GetUserId();
        var guestLines = GuestCartCookie.Read(HttpContext);

        if (guestLines.Count > 0 && !HttpContext.Response.HasStarted)
        {
            await _cartService.MergeGuestCartAsync(userId, guestLines, HttpContext.RequestAborted);
            GuestCartCookie.Clear(HttpContext);
        }

        var count = await _cartService.GetItemCountAsync(userId, HttpContext.RequestAborted);
        return View(count);
    }
}
