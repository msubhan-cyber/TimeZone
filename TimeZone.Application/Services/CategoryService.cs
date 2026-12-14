using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow) => _uow = uow;

    private IGenericRepository<Category> Repo => _uow.Repository<Category>();

    private static CategoryDto ToDto(Category c) => new(c.Id, c.Name, c.Description, c.IsActive);

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false)
    {
        var list = includeInactive ? await Repo.GetAllAsync() : await Repo.FindAsync(c => c.IsActive);
        return list.OrderBy(c => c.Name).Select(ToDto).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var c = await Repo.GetByIdAsync(id);
        return c is null ? null : ToDto(c);
    }

    public async Task<Result<int>> CreateAsync(CategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result.Failure<int>("Name is required.");

        var name = dto.Name.Trim();
        if (await Repo.AnyAsync(c => c.Name == name))
            return Result.Failure<int>("A category with this name already exists.");

        var category = new Category { Name = name, Description = dto.Description, IsActive = dto.IsActive };
        await Repo.AddAsync(category);
        await _uow.SaveChangesAsync();
        return Result.Success(category.Id);
    }

    public async Task<Result> UpdateAsync(CategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result.Failure("Name is required.");

        var category = await Repo.GetByIdAsync(dto.Id);
        if (category is null) return Result.Failure("Category not found.");

        var name = dto.Name.Trim();
        if (await Repo.AnyAsync(c => c.Name == name && c.Id != dto.Id))
            return Result.Failure("A category with this name already exists.");

        category.Name = name;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;
        await _uow.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> SetActiveAsync(int id, bool isActive)
    {
        var category = await Repo.GetByIdAsync(id);
        if (category is null) return Result.Failure("Category not found.");

        category.IsActive = isActive;
        await _uow.SaveChangesAsync();
        return Result.Success();
    }
}