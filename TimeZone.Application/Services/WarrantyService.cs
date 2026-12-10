using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Warranties;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class WarrantyService : IWarrantyService
{
    private readonly IUnitOfWork _unitOfWork;

    public WarrantyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<IReadOnlyList<WarrantyPolicyDto>> GetPoliciesAsync(bool includeInactive = false, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<WarrantyPolicyDto?> GetPolicyAsync(int id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result<int>> CreatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> UpdatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<Result> SetPolicyActiveAsync(int id, bool isActive, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<WarrantyDto>> GetMyWarrantiesAsync(string userId, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<WarrantyDto?> GetMyWarrantyAsync(string userId, int warrantyId, CancellationToken ct = default)
        => throw new NotImplementedException();
}