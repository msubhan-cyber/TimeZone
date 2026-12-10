using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class ProductService : IProductService
{
    public Task<PagedResult<ProductListDto>> SearchAsync(ProductFilterDto filter)
        => throw new NotImplementedException();

    public Task<ProductDetailDto?> GetDetailsAsync(int id)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<ProductDetailDto>> GetForCompareAsync(IEnumerable<int> ids)
        => throw new NotImplementedException();

    public Task<Result<int>> CreateAsync(ProductFormDto dto, IEnumerable<string> imageUrls)
        => throw new NotImplementedException();

    public Task<Result> UpdateAsync(ProductFormDto dto, IEnumerable<string>? newImageUrls)
        => throw new NotImplementedException();

    public Task<Result> SetActiveAsync(int id, bool isActive)
        => throw new NotImplementedException();
}