using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Constants;
using TimeZone.Web.ViewModels.Admin;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class WarrantyPoliciesController : Controller
{
    private readonly IWarrantyService _warrantyService;

    public WarrantyPoliciesController(IWarrantyService warrantyService)
    {
        _warrantyService = warrantyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var policies = await _warrantyService.GetPoliciesAsync(includeInactive: true, ct);
        return View(policies);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new WarrantyPolicyFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WarrantyPolicyFormViewModel model, CancellationToken ct)
    {
        model.Id = 0;

        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _warrantyService.CreatePolicyAsync(model.ToDto(), ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not create the policy.");
            return View("Form", model);
        }

        TempData["Success"] = $"Warranty policy \"{model.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var policy = await _warrantyService.GetPolicyAsync(id, ct);
        if (policy is null)
            return NotFound();

        return View("Form", WarrantyPolicyFormViewModel.From(policy));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WarrantyPolicyFormViewModel model, CancellationToken ct)
    {
        model.Id = id;

        if (!ModelState.IsValid)
            return View("Form", model);

        var result = await _warrantyService.UpdatePolicyAsync(model.ToDto(), ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Could not update the policy.");
            return View("Form", model);
        }

        TempData["Success"] = $"Warranty policy \"{model.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool isActive, CancellationToken ct)
    {
        var result = await _warrantyService.SetPolicyActiveAsync(id, isActive, ct);

        if (result.Succeeded)
            TempData["Success"] = isActive ? "Policy activated." : "Policy deactivated.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Index));
    }
}