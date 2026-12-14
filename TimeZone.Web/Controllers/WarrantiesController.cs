using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.Extensions;

namespace TimeZone.Web.Controllers;

[Authorize(Roles = RoleNames.Customer)]
public class WarrantiesController : Controller
{
    private readonly IWarrantyService _warrantyService;

    public WarrantiesController(IWarrantyService warrantyService)
    {
        _warrantyService = warrantyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var warranties = await _warrantyService.GetMyWarrantiesAsync(User.GetUserId(), ct);
        return View(warranties);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var warranty = await _warrantyService.GetMyWarrantyAsync(User.GetUserId(), id, ct);
        if (warranty is null)
            return NotFound();

        return View(warranty);
    }
}