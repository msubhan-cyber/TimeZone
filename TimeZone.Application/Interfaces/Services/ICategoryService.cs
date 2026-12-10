using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetAllAsync(bool includeInactive = false);
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(CategoryDto dto);
        Task<Result> UpdateAsync(CategoryDto dto);
        Task<Result> SetActiveAsync(int id, bool isActive);
    }
}
