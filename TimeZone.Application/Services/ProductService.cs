using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventory;

    public ProductService(IUnitOfWork uow, IInventoryService inventory)
    {
        _uow = uow;
        _inventory = inventory;
    }

    private static string? PrimaryImage(Product p) =>
        p.Images.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder).FirstOrDefault()?.ImageUrl;

    private static ProductListDto ToListDto(Product p) =>
    new(
        p.Id,
        p.Name,
        p.Brand?.Name ?? "",
        p.Category?.Name ?? "",
        p.Price,
        p.DiscountPrice,
        PrimaryImage(p),
        p.StockQuantity > 0,
        p.IsActive);


    private static ProductDetailDto ToDetailDto(Product p) =>
        new(
            p.Id,
            p.Name,
            p.SKU,
            p.ProductType,
            p.Description,
            p.CategoryId,
            p.Category?.Name ?? "",
            p.BrandId,
            p.Brand?.Name ?? "",
            p.Price,
            p.DiscountPrice,
            p.StockQuantity,
            p.WarrantyPolicyId,
            p.Images.OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .ToList(),
            p.Specification?.MovementType,
            p.Specification?.CaseMaterial,
            p.Specification?.StrapMaterial,
            p.Specification?.DialColor,
            p.Specification?.CaseDiameterMm,
            p.Specification?.WaterResistance,
            p.Specification?.GlassType,
            p.Specification?.Gender,
            p.IsActive,
            p.Images
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.SortOrder)
                .Select(i => new ProductImageDto(
                    i.Id,
                    i.ImageUrl,
                    i.IsPrimary,
                    i.SortOrder))
                .ToList());


    public async Task<PagedResult<ProductListDto>> SearchAsync(ProductFilterDto filter)
    {
        var page = await _uow.Products.SearchAsync(filter);
        var items = page.Items.Select(ToListDto).ToList();
        return new PagedResult<ProductListDto>(items, page.TotalCount, page.PageNumber, page.PageSize);
    }

    public async Task<ProductDetailDto?> GetDetailsAsync(int id)
    {
        var p = await _uow.Products.GetDetailsAsync(id);
        return p is null ? null : ToDetailDto(p);
    }

    public async Task<IReadOnlyList<ProductDetailDto>> GetForCompareAsync(IEnumerable<int> ids)
    {
        var products = await _uow.Products.GetByIdsAsync(ids);
        return products.Select(ToDetailDto).ToList();
    }

    private static string? Validate(ProductFormDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return "Name is required.";
        if (string.IsNullOrWhiteSpace(dto.SKU)) return "SKU is required.";
        if (dto.Price < 0) return "Price cannot be negative.";
        if (dto.DiscountPrice.HasValue && dto.DiscountPrice.Value >= dto.Price)
            return "Discount price must be less than the price.";
        if (dto.LowStockThreshold < 0) return "Low stock threshold cannot be negative.";
        return null;
    }

    private static void ApplySpec(Product p, ProductFormDto dto)
    {
        if (dto.ProductType != ProductType.Watch || string.IsNullOrWhiteSpace(dto.MovementType))
            return;

        var spec = p.Specification ?? new WatchSpecification();
        spec.MovementType = dto.MovementType.Trim();
        spec.CaseMaterial = dto.CaseMaterial;
        spec.StrapMaterial = dto.StrapMaterial;
        spec.DialColor = dto.DialColor;
        spec.CaseDiameterMm = dto.CaseDiameterMm;
        spec.WaterResistance = dto.WaterResistance;
        spec.GlassType = dto.GlassType;
        spec.Gender = dto.Gender;
        p.Specification = spec;
    }

    public async Task<Result<int>> CreateAsync(ProductFormDto dto, IEnumerable<string> imageUrls)
    {
        var error = Validate(dto);
        if (error is not null) return Result.Failure<int>(error);

        if (await _uow.Products.SkuExistsAsync(dto.SKU.Trim()))
            return Result.Failure<int>("A product with this SKU already exists.");

        var product = new Product
        {
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            WarrantyPolicyId = dto.WarrantyPolicyId,
            Name = dto.Name.Trim(),
            SKU = dto.SKU.Trim(),
            ProductType = dto.ProductType,
            Description = dto.Description,
            Price = dto.Price,
            DiscountPrice = dto.DiscountPrice,
            StockQuantity = 0,                       // opening stock is added through the inventory service
            LowStockThreshold = dto.LowStockThreshold,
            IsActive = dto.IsActive
        };

        var order = 0;
        foreach (var url in imageUrls ?? Enumerable.Empty<string>())
        {
            product.Images.Add(new ProductImage { ImageUrl = url, IsPrimary = order == 0, SortOrder = order });
            order++;
        }

        ApplySpec(product, dto);

        await _uow.Products.AddAsync(product);
        await _uow.SaveChangesAsync();

        if (dto.StockQuantity > 0)
        {
            var stock = await _inventory.AddStockAsync(product.Id, dto.StockQuantity, "Opening stock");
            if (!stock.Succeeded)
                return Result.Failure<int>("Product created, but adding opening stock failed: " + stock.Error);
        }

        return Result.Success(product.Id);
    }


    public async Task<Result> UpdateAsync(
        ProductFormDto dto,
        IEnumerable<string>? newImageUrls,
        IEnumerable<int>? removeImageIds)
    {
        if (dto.Id is null)
            return Result.Failure("Product id is missing.");

        var error = Validate(dto);
        if (error is not null)
            return Result.Failure(error);

        var product = await _uow.Products.GetDetailsAsync(dto.Id.Value);
        if (product is null)
            return Result.Failure("Product not found.");

        if (await _uow.Products.SkuExistsAsync(dto.SKU.Trim(), product.Id))
            return Result.Failure("A product with this SKU already exists.");

        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.WarrantyPolicyId = dto.WarrantyPolicyId;
        product.Name = dto.Name.Trim();
        product.SKU = dto.SKU.Trim();
        product.ProductType = dto.ProductType;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.DiscountPrice = dto.DiscountPrice;
        product.LowStockThreshold = dto.LowStockThreshold;
        product.IsActive = dto.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        // Remove only images belonging to this product.
        var idsToRemove = (removeImageIds ?? Enumerable.Empty<int>())
            .ToHashSet();

        var imagesToRemove = product.Images
            .Where(i => idsToRemove.Contains(i.Id))
            .ToList();

        foreach (var image in imagesToRemove)
        {
            product.Images.Remove(image);
            _uow.Products.Update(product);
        }

        // Add new images.
        if (newImageUrls is not null)
        {
            var next = product.Images.Count == 0
                ? 0
                : product.Images.Max(i => i.SortOrder) + 1;

            foreach (var url in newImageUrls)
            {
                product.Images.Add(new ProductImage
                {
                    ImageUrl = url,
                    IsPrimary = product.Images.Count == 0,
                    SortOrder = next++
                });
            }
        }

        // Ensure one remaining image is primary.
        if (product.Images.Count > 0 && !product.Images.Any(i => i.IsPrimary))
        {
            product.Images
                .OrderBy(i => i.SortOrder)
                .First()
                .IsPrimary = true;
        }

        ApplySpec(product, dto);

        await _uow.SaveChangesAsync();
        return Result.Success();
    }


    public async Task<Result> SetActiveAsync(int id, bool isActive)
    {
        var product = await _uow.Products.GetByIdAsync(id);
        if (product is null) return Result.Failure("Product not found.");

        product.IsActive = isActive;
        product.UpdatedAt = DateTime.UtcNow;
        await _uow.SaveChangesAsync();
        return Result.Success();
    }
}