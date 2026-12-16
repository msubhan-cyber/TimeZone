using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<PagedResult<ProductListDto>> SearchAsync(ProductFilterDto filter);
        Task<ProductDetailDto?> GetDetailsAsync(int id);
        Task<IReadOnlyList<ProductDetailDto>> GetForCompareAsync(IEnumerable<int> ids);
        Task<Result<int>> CreateAsync(ProductFormDto dto, IEnumerable<string> imageUrls);
        Task<Result> UpdateAsync(
    ProductFormDto dto,
    IEnumerable<string>? newImageUrls,
    IEnumerable<int>? removeImageIds);
        Task<Result> SetActiveAsync(int id, bool isActive);
    }
}
