using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Product?> GetByIdAsync(int id)
        => throw new NotImplementedException();

    public Task<Product?> GetDetailsAsync(int id)
        => throw new NotImplementedException();

    public Task<PagedResult<Product>> SearchAsync(ProductFilterDto filter)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids)
        => throw new NotImplementedException();

    public Task<bool> SkuExistsAsync(string sku, int? excludeId = null)
        => throw new NotImplementedException();

    public Task AddAsync(Product product)
        => throw new NotImplementedException();

    public void Update(Product product)
        => throw new NotImplementedException();
}