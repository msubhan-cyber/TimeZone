using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.Extensions;
using TimeZone.Web.Models;
using TimeZone.Web.ViewModels.Catalog;

namespace TimeZone.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IBrandService _brandService;
        private readonly IReviewService _reviewService;

        public HomeController(
            IProductService productService,
            IBrandService brandService,
            IReviewService reviewService)
        {
            _productService = productService;
            _brandService = brandService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var latest = await _productService.SearchAsync(new ProductFilterDto
            {
                SortBy = "newest",
                Page = 1,
                PageSize = 24
            });

            var popular = await _productService.SearchAsync(new ProductFilterDto
            {
                SortBy = "popular",
                Page = 1,
                PageSize = 3
            });

            var model = new HomeViewModel
            {
                NewArrivals = latest.Items.Take(6).ToList(),
                BestSellers = popular.Items.ToList(),
                OnSale = latest.Items.Where(p => p.DiscountPrice.HasValue).Take(4).ToList(),
                Brands = (await _brandService.GetAllAsync()).Take(12).ToList()
            };

            var ids = model.NewArrivals.Select(p => p.Id)
                .Concat(model.BestSellers.Select(p => p.Id))
                .Concat(model.OnSale.Select(p => p.Id));
            ViewData[ProductRatingExtensions.ViewDataKey] = await _reviewService.GetRatingsAsync(ids);

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
