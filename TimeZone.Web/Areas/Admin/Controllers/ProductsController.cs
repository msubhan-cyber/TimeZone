
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Web.ViewModels.Admin;

namespace TimeZone.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IBrandService _brandService;
    private readonly IFileStorageService _fileStorage;
    private readonly IWarrantyService _warrantyService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IBrandService brandService,
        IFileStorageService fileStorage,
        IWarrantyService warrantyService,
        ILogger<ProductsController> logger)
    {
        _productService = productService;
        _categoryService = categoryService;
        _brandService = brandService;
        _fileStorage = fileStorage;
        _warrantyService = warrantyService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.SearchAsync(
            new ProductFilterDto
            {
                Page = 1,
                PageSize = 100,
                IncludeInactive = true
            });

        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new ProductFormViewModel();

        await LoadDropdownsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            LogModelErrors();
            await LoadDropdownsAsync(viewModel);
            return View(viewModel);
        }

        var imageUrls = new List<string>();

        try
        {
            await SaveImagesAsync(viewModel.NewImages, imageUrls);

            var result = await _productService.CreateAsync(
                viewModel.Product,
                imageUrls);

            if (!result.Succeeded)
            {
                await CleanupImagesAsync(imageUrls);

                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Product creation failed.");

                await LoadDropdownsAsync(viewModel);
                return View(viewModel);
            }

            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating a product.");

            await CleanupImagesAsync(imageUrls);

            ModelState.AddModelError(
                string.Empty,
                "Product creation failed. Check the application log for details.");

            await LoadDropdownsAsync(viewModel);
            return View(viewModel);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetDetailsAsync(id);

        if (product is null)
            return NotFound();

        var viewModel = new ProductFormViewModel
        {
            Product = new ProductFormDto
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                ProductType = product.ProductType,
                Description = product.Description,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                WarrantyPolicyId = product.WarrantyPolicyId,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                StockQuantity = product.StockQuantity,
                MovementType = product.MovementType,
                CaseMaterial = product.CaseMaterial,
                StrapMaterial = product.StrapMaterial,
                DialColor = product.DialColor,
                CaseDiameterMm = product.CaseDiameterMm,
                WaterResistance = product.WaterResistance,
                GlassType = product.GlassType,
                Gender = product.Gender
            },
            ExistingImages = product.Images
        };

        await LoadDropdownsAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        ProductFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            LogModelErrors();

            await LoadDropdownsAsync(viewModel);

            var existing = await _productService.GetDetailsAsync(
                viewModel.Product.Id!.Value);

            viewModel.ExistingImages =
                existing?.Images ?? Array.Empty<ProductImageDto>();

            return View(viewModel);
        }

        var imageUrls = new List<string>();

        try
        {
            await SaveImagesAsync(viewModel.NewImages, imageUrls);

            var existingProduct = await _productService.GetDetailsAsync(
                viewModel.Product.Id!.Value);

            if (existingProduct is null)
                return NotFound();

            var removedImageUrls = existingProduct.Images
                .Where(i => viewModel.Product.RemoveImageIds.Contains(i.Id))
                .Select(i => i.ImageUrl)
                .ToList();

            var result = await _productService.UpdateAsync(
                viewModel.Product,
                imageUrls,
                viewModel.Product.RemoveImageIds);

            if (!result.Succeeded)
            {
                await CleanupImagesAsync(imageUrls);

                ModelState.AddModelError(
                    string.Empty,
                    result.Error ?? "Product update failed.");

                viewModel.ExistingImages = existingProduct.Images;

                await LoadDropdownsAsync(viewModel);

                return View(viewModel);
            }

            foreach (var imageUrl in removedImageUrls)
            {
                try
                {
                    await _fileStorage.DeleteAsync(imageUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to delete product image: {ImageUrl}",
                        imageUrl);
                }
            }

            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while updating product {ProductId}.",
                viewModel.Product.Id);

            await CleanupImagesAsync(imageUrls);

            ModelState.AddModelError(
                string.Empty,
                "Product update failed. Check the application log for details.");

            await LoadDropdownsAsync(viewModel);

            var existing = await _productService.GetDetailsAsync(
                viewModel.Product.Id!.Value);

            viewModel.ExistingImages =
                existing?.Images ?? Array.Empty<ProductImageDto>();

            return View(viewModel);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var product = await _productService.GetDetailsAsync(id);

        if (product is null)
            return NotFound();

        var result = await _productService.SetActiveAsync(
            id,
            !product.IsActive);

        if (!result.Succeeded)
        {
            TempData["Error"] =
                result.Error ?? "Unable to update product status.";
        }
        else
        {
            TempData["Success"] =
                "Product status updated successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void LogModelErrors()
    {
        var errors = ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(e =>
                $"{x.Key}: {e.ErrorMessage}"));

        foreach (var error in errors)
            _logger.LogWarning(
                "Product validation error: {Error}",
                error);
    }

    private async Task SaveImagesAsync(
        List<IFormFile> images,
        List<string> imageUrls)
    {
        foreach (var image in images)
        {
            if (image == null || image.Length == 0)
                continue;

            await using var stream = image.OpenReadStream();

            var imageUrl = await _fileStorage.SaveAsync(
                stream,
                image.FileName,
                "products");

            imageUrls.Add(imageUrl);
        }
    }

    private async Task CleanupImagesAsync(List<string> imageUrls)
    {
        foreach (var imageUrl in imageUrls)
        {
            try
            {
                await _fileStorage.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to clean up uploaded image: {ImageUrl}",
                    imageUrl);
            }
        }
    }

    private async Task LoadDropdownsAsync(
        ProductFormViewModel viewModel)
    {
        viewModel.Categories = await _categoryService.GetAllAsync();
        viewModel.Brands = await _brandService.GetAllAsync();
        viewModel.WarrantyPolicies = await _warrantyService.GetPoliciesAsync(includeInactive: false);
    }
}
