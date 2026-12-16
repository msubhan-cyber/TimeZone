
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.Extensions;
using TimeZone.Web.ViewModels.Catalog;

namespace TimeZone.Web.Controllers;

public class CompareController : Controller
{
    private const string CompareSessionKey = "CompareProductIds";
    private const int MaxCompareProducts = 4;

    private readonly IProductService _productService;

    public CompareController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var ids = GetCompareIds();

        var products = ids.Count == 0
            ? Array.Empty<global::TimeZone.Application.DTOs.Catalog.ProductDetailDto>()
            : await _productService.GetForCompareAsync(ids);

        var viewModel = new CompareViewModel
        {
            Products = products,
            MaxProducts = MaxCompareProducts
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(int id)
    {
        if (id <= 0)
            return BadRequest();

        var ids = GetCompareIds();

        if (ids.Contains(id))
        {
            TempData["Error"] = "This product is already in comparison.";
            return RedirectToAction("Details", "Products", new { id });
        }

        if (ids.Count >= MaxCompareProducts)
        {
            TempData["Error"] = $"You can compare a maximum of {MaxCompareProducts} products.";
            return RedirectToAction(nameof(Index));
        }

        ids.Add(id);
        SaveCompareIds(ids);

        TempData["Success"] = "Product added to comparison.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var ids = GetCompareIds();

        ids.Remove(id);
        SaveCompareIds(ids);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        HttpContext.Session.Remove(CompareSessionKey);

        return RedirectToAction(nameof(Index));
    }

    private List<int> GetCompareIds()
    {
        return HttpContext.Session.GetObject<List<int>>(
            CompareSessionKey) ?? new List<int>();
    }

    private void SaveCompareIds(List<int> ids)
    {
        HttpContext.Session.SetObject(CompareSessionKey, ids);
    }
}
