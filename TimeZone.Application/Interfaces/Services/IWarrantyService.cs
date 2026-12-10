using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Warranties;

namespace TimeZone.Application.Interfaces.Services;

public interface IWarrantyService
{
    Task<IReadOnlyList<WarrantyPolicyDto>> GetPoliciesAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<WarrantyPolicyDto?> GetPolicyAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CreatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default);
    Task<Result> UpdatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default);
    Task<Result> SetPolicyActiveAsync(int id, bool isActive, CancellationToken ct = default);

    Task<IReadOnlyList<WarrantyDto>> GetMyWarrantiesAsync(string userId, CancellationToken ct = default);
    Task<WarrantyDto?> GetMyWarrantyAsync(string userId, int warrantyId, CancellationToken ct = default);
}