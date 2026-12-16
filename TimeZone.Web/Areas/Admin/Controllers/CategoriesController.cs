
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(
        ICategoryService categoryService,
        ILogger<CategoriesController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryService.GetAllAsync(
            includeInactive: true);

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var result = await _categoryService.CreateAsync(dto);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Category creation failed.");

                return View(dto);
            }

            TempData["Success"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category.");

            ModelState.AddModelError(
                string.Empty,
                "Category creation failed. Please try again.");

            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category is null)
            return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            var result = await _categoryService.UpdateAsync(dto);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Category update failed.");

                return View(dto);
            }

            TempData["Success"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error updating category {CategoryId}.",
                dto.Id);

            ModelState.AddModelError(
                string.Empty,
                "Category update failed. Please try again.");

            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category is null)
            return NotFound();

        var result = await _categoryService.SetActiveAsync(
            id,
            !category.IsActive);

        if (!result.Succeeded)
        {
            TempData["Error"] =
                result.Error ?? "Unable to update category status.";
        }
        else
        {
            TempData["Success"] =
                "Category status updated successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}
