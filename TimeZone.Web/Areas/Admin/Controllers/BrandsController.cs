
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BrandsController : Controller
{
    private readonly IBrandService _brandService;
    private readonly ILogger<BrandsController> _logger;

    public BrandsController(
        IBrandService brandService,
        ILogger<BrandsController> logger)
    {
        _brandService = brandService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var brands = await _brandService.GetAllAsync(
            includeInactive: true);

        return View(brands);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var result = await _brandService.CreateAsync(dto);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Brand creation failed.");

                return View(dto);
            }

            TempData["Success"] = "Brand created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating brand.");

            ModelState.AddModelError(
                string.Empty,
                "Brand creation failed. Please try again.");

            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand is null)
            return NotFound();

        return View(brand);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BrandDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var result = await _brandService.UpdateAsync(dto);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Brand update failed.");

                return View(dto);
            }

            TempData["Success"] = "Brand updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error updating brand {BrandId}.",
                dto.Id);

            ModelState.AddModelError(
                string.Empty,
                "Brand update failed. Please try again.");

            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand is null)
            return NotFound();

        var result = await _brandService.SetActiveAsync(
            id,
            !brand.IsActive);

        if (!result.Succeeded)
        {
            TempData["Error"] =
                result.Error ?? "Unable to update brand status.";
        }
        else
        {
            TempData["Success"] =
                "Brand status updated successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}
