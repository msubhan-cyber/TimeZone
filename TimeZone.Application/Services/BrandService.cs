using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class BrandService : IBrandService
{
    public Task<IReadOnlyList<BrandDto>> GetAllAsync(bool includeInactive = false)
        => throw new NotImplementedException();

    public Task<BrandDto?> GetByIdAsync(int id)
        => throw new NotImplementedException();

    public Task<Result<int>> CreateAsync(BrandDto dto)
        => throw new NotImplementedException();

    public Task<Result> UpdateAsync(BrandDto dto)
        => throw new NotImplementedException();

    public Task<Result> SetActiveAsync(int id, bool isActive)
        => throw new NotImplementedException();
}