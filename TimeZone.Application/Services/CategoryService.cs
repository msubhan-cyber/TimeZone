using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class CategoryService : ICategoryService
{
    public Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false)
        => throw new NotImplementedException();

    public Task<CategoryDto?> GetByIdAsync(int id)
        => throw new NotImplementedException();

    public Task<Result<int>> CreateAsync(CategoryDto dto)
        => throw new NotImplementedException();

    public Task<Result> UpdateAsync(CategoryDto dto)
        => throw new NotImplementedException();

    public Task<Result> SetActiveAsync(int id, bool isActive)
        => throw new NotImplementedException();
}