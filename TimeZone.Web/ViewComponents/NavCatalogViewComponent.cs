using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.ViewModels.Catalog;

namespace TimeZone.Web.ViewComponents;

public class NavCatalogViewComponent : ViewComponent
{
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;

    public NavCatalogViewComponent(ICategoryService categoryService, IBrandService brandService)
    {
        _categoryService = categoryService;
        _brandService = brandService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new NavCatalogViewModel
        {
            Categories = await _categoryService.GetAllAsync(),
            Brands = await _brandService.GetAllAsync()
        };

        return View(model);
    }
}
