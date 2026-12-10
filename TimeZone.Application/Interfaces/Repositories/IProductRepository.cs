using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);                       // contract used by B (price, discount, stock, image)
    Task<Product?> GetDetailsAsync(int id);                    // with images, spec, brand, category
    Task<PagedResult<Product>> SearchAsync(ProductFilterDto filter);
    Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids);   // compare page
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null);
    Task AddAsync(Product product);
    void Update(Product product);
}