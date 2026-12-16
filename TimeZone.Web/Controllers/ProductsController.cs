
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.ViewModels.Catalog;

namespace TimeZone.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;
    private readonly IReviewService _reviewService;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IBrandService brandService,
        IReviewService reviewService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _brandService = brandService;
        _reviewService = reviewService;
    }

    public async Task<IActionResult> Index(
        [FromQuery] ProductFilterDto filter)
    {
        var products = await _productService.SearchAsync(filter);

        var viewModel = new ProductListViewModel
        {
            Products = products,
            Filter = filter,
            Categories = await _categoryService.GetAllAsync(),
            Brands = await _brandService.GetAllAsync()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
            return NotFound();

        var product = await _productService.GetDetailsAsync(id);

        if (product == null)
            return NotFound();

        var reviews = await _reviewService.GetApprovedForProductAsync(id);
        var averageRating = await _reviewService.GetAverageRatingAsync(id);

        var viewModel = new ProductDetailsViewModel
        {
            Product = product,
            Reviews = reviews,
            AverageRating = averageRating
        };

        return View(viewModel);
    }
}
