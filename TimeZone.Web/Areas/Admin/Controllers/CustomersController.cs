
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CustomersController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 10;

        var customers = await _customerService.GetCustomersAsync(
            search, page, pageSize);

        ViewBag.Search = search;

        return View(customers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(string userId, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest();

        var result = await _customerService.SetActiveAsync(userId, isActive);

        if (!result.Succeeded)
            TempData["Error"] = result.Error ?? "Unable to update customer status.";
        else
            TempData["Success"] = isActive
                ? "Customer activated successfully."
                : "Customer deactivated successfully.";

        return RedirectToAction(nameof(Index));
    }
}
