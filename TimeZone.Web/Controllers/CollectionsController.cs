using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Web.Controllers;

public class CollectionsController : Controller
{
    private readonly IBrandService _brandService;
    private readonly ICategoryService _categoryService;

    public CollectionsController(IBrandService brandService, ICategoryService categoryService)
    {
        _brandService = brandService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Brands()
    {
        var brands = await _brandService.GetAllAsync();
        return View(brands);
    }

    public async Task<IActionResult> Brand(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand == null || !brand.IsActive)
            return NotFound();

        return RedirectToAction("Index", "Products", new { BrandId = id });
    }

    public async Task<IActionResult> Categories()
    {
        var categories = await _categoryService.GetAllAsync();
        return View(categories);
    }
}
