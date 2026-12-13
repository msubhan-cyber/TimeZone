using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var reviews = await _reviewService.GetPendingAsync(ct);
        return View(reviews);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, CancellationToken ct)
    {
        var result = await _reviewService.ApproveAsync(id, ct);

        if (result.Succeeded)
            TempData["Success"] = "Review approved. It is now visible on the product page.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, CancellationToken ct)
    {
        var result = await _reviewService.RejectAsync(id, ct);

        if (result.Succeeded)
            TempData["Success"] = "Review rejected.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}