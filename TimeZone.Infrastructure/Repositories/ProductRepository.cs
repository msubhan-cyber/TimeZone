
using Microsoft.EntityFrameworkCore;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Used by B (cart, checkout): price, discount, stock and primary image
    public async Task<Product?> GetByIdAsync(int id)
        => await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

    // Product details page and admin edit form
    public async Task<Product?> GetDetailsAsync(int id)
        => await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.WarrantyPolicy)
            .Include(p => p.Images)
            .Include(p => p.Specification)
            .FirstOrDefaultAsync(p => p.Id == id);

    // Customer product list: active products only
    public async Task<PagedResult<Product>> SearchAsync(ProductFilterDto filter)
    {
        var page = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize < 1 ? 12 : filter.PageSize;

        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Specification)
            .AsQueryable();

        if (!filter.IncludeInactive)
            query = query.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.SKU.Contains(term) ||
                p.Brand.Name.Contains(term));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);

        if (filter.BrandId.HasValue)
            query = query.Where(p => p.BrandId == filter.BrandId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => (p.DiscountPrice ?? p.Price) >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => (p.DiscountPrice ?? p.Price) <= filter.MaxPrice.Value);

        if (filter.Gender.HasValue)
            query = query.Where(p =>
                p.Specification != null &&
                p.Specification.Gender == filter.Gender.Value);

        if (filter.ProductType.HasValue)
            query = query.Where(p => p.ProductType == filter.ProductType.Value);

        if (filter.InStockOnly)
            query = query.Where(p => p.StockQuantity > 0);

        query = filter.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.DiscountPrice ?? p.Price),
            "price_desc" => query.OrderByDescending(p => p.DiscountPrice ?? p.Price),
            "name" => query.OrderBy(p => p.Name),
            "popular" => query
                .OrderByDescending(p => _context.OrderItems
                    .Where(oi => oi.ProductId == p.Id && oi.Order.Status != OrderStatus.Cancelled)
                    .Sum(oi => (int?)oi.Quantity) ?? 0)
                .ThenByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product>(items, total, page, pageSize);
    }

    // Compare page
    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();

        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Specification)
            .Where(p => idList.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<bool> SkuExistsAsync(string sku, int? excludeId = null)
        => await _context.Products.AnyAsync(p =>
            p.SKU == sku && (excludeId == null || p.Id != excludeId.Value));

    public async Task AddAsync(Product product)
        => await _context.Products.AddAsync(product);

    public void Update(Product product)
        => _context.Products.Update(product);
}
