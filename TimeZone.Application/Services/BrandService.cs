using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Application.Services;

public class BrandService : IBrandService
{
    private readonly IUnitOfWork _uow;

    public BrandService(IUnitOfWork uow) => _uow = uow;

    private IGenericRepository<Brand> Repo => _uow.Repository<Brand>();

    private static BrandDto ToDto(Brand b) => new(b.Id, b.Name, b.LogoUrl, b.Description, b.IsActive);

    public async Task<IReadOnlyList<BrandDto>> GetAllAsync(bool includeInactive = false)
    {
        var list = includeInactive ? await Repo.GetAllAsync() : await Repo.FindAsync(b => b.IsActive);
        return list.OrderBy(b => b.Name).Select(ToDto).ToList();
    }

    public async Task<BrandDto?> GetByIdAsync(int id)
    {
        var b = await Repo.GetByIdAsync(id);
        return b is null ? null : ToDto(b);
    }

    public async Task<Result<int>> CreateAsync(BrandDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result.Failure<int>("Name is required.");

        var name = dto.Name.Trim();
        if (await Repo.AnyAsync(b => b.Name == name))
            return Result.Failure<int>("A brand with this name already exists.");

        var brand = new Brand { Name = name, LogoUrl = dto.LogoUrl, Description = dto.Description, IsActive = dto.IsActive };
        await Repo.AddAsync(brand);
        await _uow.SaveChangesAsync();
        return Result.Success(brand.Id);
    }

    public async Task<Result> UpdateAsync(BrandDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result.Failure("Name is required.");

        var brand = await Repo.GetByIdAsync(dto.Id);
        if (brand is null) return Result.Failure("Brand not found.");

        var name = dto.Name.Trim();
        if (await Repo.AnyAsync(b => b.Name == name && b.Id != dto.Id))
            return Result.Failure("A brand with this name already exists.");

        brand.Name = name;
        brand.LogoUrl = dto.LogoUrl;
        brand.Description = dto.Description;
        brand.IsActive = dto.IsActive;
        await _uow.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> SetActiveAsync(int id, bool isActive)
    {
        var brand = await Repo.GetByIdAsync(id);
        if (brand is null) return Result.Failure("Brand not found.");

        brand.IsActive = isActive;
        await _uow.SaveChangesAsync();
        return Result.Success();
    }
}