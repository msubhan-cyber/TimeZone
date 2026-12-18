using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.ViewComponents;

public class UserNameViewComponent : ViewComponent
{
    private readonly ICustomerService _customerService;

    public UserNameViewComponent(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        string? fullName = null;

        if (!string.IsNullOrEmpty(userId))
        {
            var profile = await _customerService.GetProfileAsync(userId);
            fullName = profile?.FullName;
        }

        if (string.IsNullOrWhiteSpace(fullName))
            fullName = UserClaimsPrincipal.Identity?.Name ?? string.Empty;

        return Content(fullName);
    }
}
