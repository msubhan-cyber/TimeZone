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
        if (User.Identity?.IsAuthenticated != true || !HttpContext.User.IsInRole(RoleNames.Customer))
            return Content(string.Empty);

        var count = await _cartService.GetItemCountAsync(HttpContext.User.GetUserId(), HttpContext.RequestAborted);
        return View(count);
    }
}