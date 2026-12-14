using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Domain.Enums;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class ReturnsController : Controller
{
    private const int PageSize = 10;
    private readonly IReturnService _returnService;

    public ReturnsController(IReturnService returnService)
    {
        _returnService = returnService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ReturnStatus? status, int page = 1, CancellationToken ct = default)
    {
        if (page < 1)
            page = 1;

        var returns = await _returnService.GetReturnsAsync(status, page, PageSize, ct);
        ViewBag.Status = status;

        return View(returns);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var request = await _returnService.GetReturnAsync(id, ct);
        if (request is null)
            return NotFound();

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? remarks, CancellationToken ct)
    {
        var result = await _returnService.ApproveAsync(id, remarks, ct);
        SetMessage(result.Succeeded, "Return approved. Waiting for the customer to send the items.", result.Error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string remarks, CancellationToken ct)
    {
        var result = await _returnService.RejectAsync(id, remarks, ct);
        SetMessage(result.Succeeded, "Return rejected.", result.Error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReceived(int id, CancellationToken ct)
    {
        var result = await _returnService.MarkReceivedAsync(id, ct);
        SetMessage(result.Succeeded, "Items received. Stock has been updated.", result.Error);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Refund(int id, decimal? amount, string? remarks, CancellationToken ct)
    {
        var result = await _returnService.RefundAsync(id, amount, remarks, ct);
        SetMessage(result.Succeeded, "Refund recorded.", result.Error);
        return RedirectToAction(nameof(Details), new { id });
    }

    private void SetMessage(bool succeeded, string success, string? error)
    {
        if (succeeded)
            TempData["Success"] = success;
        else
            TempData["Error"] = error ?? "Something went wrong.";
    }
}