using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Catalog;

namespace TimeZone.Application.Interfaces.Services
{
    public interface IBrandService
    {
        Task<IReadOnlyList<BrandDto>> GetAllAsync(bool includeInactive = false);
        Task<BrandDto?> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(BrandDto dto);
        Task<Result> UpdateAsync(BrandDto dto);
        Task<Result> SetActiveAsync(int id, bool isActive);
    }
}
