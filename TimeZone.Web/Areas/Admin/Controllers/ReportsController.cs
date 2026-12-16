
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly IDashboardService _dashboardService;

    public ReportsController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(DateTime? from, DateTime? to)
    {
        var endDate = to?.Date ?? DateTime.Today;
        var startDate = from?.Date ?? endDate.AddDays(-30);

        if (startDate > endDate)
        {
            TempData["Error"] = "Start date cannot be after end date.";
            return RedirectToAction(nameof(Index));
        }

        var report = await _dashboardService.GetSalesReportAsync(
            startDate,
            endDate.AddDays(1).AddTicks(-1));

        return View(report);
    }
}
