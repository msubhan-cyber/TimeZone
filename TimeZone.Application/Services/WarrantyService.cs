using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Warranties;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.AfterSales;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Orders;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.Services;

public class WarrantyService : IWarrantyService
{
    private readonly IUnitOfWork _unitOfWork;

    public WarrantyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<WarrantyPolicyDto>> GetPoliciesAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var policies = includeInactive
            ? await _unitOfWork.Repository<WarrantyPolicy>().GetAllAsync(ct)
            : await _unitOfWork.Repository<WarrantyPolicy>().FindAsync(p => p.IsActive, ct);

        return policies
            .OrderBy(p => p.DurationMonths)
            .ThenBy(p => p.Name)
            .Select(ToPolicyDto)
            .ToList();
    }

    public async Task<WarrantyPolicyDto?> GetPolicyAsync(int id, CancellationToken ct = default)
    {
        var policy = await _unitOfWork.Repository<WarrantyPolicy>().GetByIdAsync(id, ct);
        return policy is null ? null : ToPolicyDto(policy);
    }

    public async Task<Result<int>> CreatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default)
    {
        var error = Validate(dto);
        if (error is not null)
            return Result.Failure<int>(error);

        var name = dto.Name.Trim();
        if (await _unitOfWork.Repository<WarrantyPolicy>().AnyAsync(p => p.Name == name, ct))
            return Result.Failure<int>("A warranty policy with this name already exists.");

        var policy = new WarrantyPolicy
        {
            Name = name,
            DurationMonths = dto.DurationMonths,
            Coverage = dto.Coverage.Trim(),
            Terms = string.IsNullOrWhiteSpace(dto.Terms) ? null : dto.Terms.Trim(),
            IsActive = dto.IsActive
        };

        await _unitOfWork.Repository<WarrantyPolicy>().AddAsync(policy, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(policy.Id);
    }

    public async Task<Result> UpdatePolicyAsync(WarrantyPolicyDto dto, CancellationToken ct = default)
    {
        var error = Validate(dto);
        if (error is not null)
            return Result.Failure(error);

        var policy = await _unitOfWork.Repository<WarrantyPolicy>().GetByIdAsync(dto.Id, ct);
        if (policy is null)
            return Result.Failure("Warranty policy not found.");

        var name = dto.Name.Trim();
        if (await _unitOfWork.Repository<WarrantyPolicy>().AnyAsync(p => p.Name == name && p.Id != dto.Id, ct))
            return Result.Failure("A warranty policy with this name already exists.");

        policy.Name = name;
        policy.DurationMonths = dto.DurationMonths;
        policy.Coverage = dto.Coverage.Trim();
        policy.Terms = string.IsNullOrWhiteSpace(dto.Terms) ? null : dto.Terms.Trim();
        policy.IsActive = dto.IsActive;

        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> SetPolicyActiveAsync(int id, bool isActive, CancellationToken ct = default)
    {
        var policy = await _unitOfWork.Repository<WarrantyPolicy>().GetByIdAsync(id, ct);
        if (policy is null)
            return Result.Failure("Warranty policy not found.");

        policy.IsActive = isActive;
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<IReadOnlyList<WarrantyDto>> GetMyWarrantiesAsync(string userId, CancellationToken ct = default)
    {
        var warranties = await _unitOfWork.Repository<Warranty>().FindAsync(w => w.OrderItem.Order.UserId == userId, ct);
        if (warranties.Count == 0)
            return new List<WarrantyDto>();

        return await ToDtosAsync(warranties, ct);
    }

    public async Task<WarrantyDto?> GetMyWarrantyAsync(string userId, int warrantyId, CancellationToken ct = default)
    {
        var warranties = await _unitOfWork.Repository<Warranty>().FindAsync(w => w.Id == warrantyId && w.OrderItem.Order.UserId == userId, ct);
        if (warranties.Count == 0)
            return null;

        var list = await ToDtosAsync(warranties, ct);
        return list.FirstOrDefault();
    }

    private async Task<IReadOnlyList<WarrantyDto>> ToDtosAsync(IReadOnlyList<Warranty> warranties, CancellationToken ct)
    {
        var orderItemIds = warranties.Select(w => w.OrderItemId).Distinct().ToList();
        var policyIds = warranties.Select(w => w.WarrantyPolicyId).Distinct().ToList();

        var orderItems = (await _unitOfWork.Repository<OrderItem>().FindAsync(i => orderItemIds.Contains(i.Id), ct))
            .ToDictionary(i => i.Id);

        var orderIds = orderItems.Values.Select(i => i.OrderId).Distinct().ToList();

        var orders = (await _unitOfWork.Orders.FindAsync(o => orderIds.Contains(o.Id), ct))
            .ToDictionary(o => o.Id);

        var policies = (await _unitOfWork.Repository<WarrantyPolicy>().FindAsync(p => policyIds.Contains(p.Id), ct))
            .ToDictionary(p => p.Id);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return warranties
            .OrderByDescending(w => w.StartDate)
            .Select(w =>
            {
                orderItems.TryGetValue(w.OrderItemId, out var item);
                Order? order = null;
                if (item is not null)
                    orders.TryGetValue(item.OrderId, out order);
                policies.TryGetValue(w.WarrantyPolicyId, out var policy);

                var status = w.Status == WarrantyStatus.Active && w.EndDate < today
                    ? WarrantyStatus.Expired
                    : w.Status;

                return new WarrantyDto(
                    w.Id,
                    w.WarrantyNumber,
                    w.OrderItemId,
                    order?.OrderNumber ?? string.Empty,
                    item?.ProductName ?? string.Empty,
                    policy?.Name ?? string.Empty,
                    policy?.Coverage ?? string.Empty,
                    policy?.Terms,
                    w.StartDate,
                    w.EndDate,
                    status);
            })
            .ToList();
    }

    private static string? Validate(WarrantyPolicyDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Please enter the policy name.";

        if (dto.DurationMonths < 1 || dto.DurationMonths > 120)
            return "Duration must be between 1 and 120 months.";

        if (string.IsNullOrWhiteSpace(dto.Coverage))
            return "Please enter what the warranty covers.";

        return null;
    }

    private static WarrantyPolicyDto ToPolicyDto(WarrantyPolicy policy) => new()
    {
        Id = policy.Id,
        Name = policy.Name,
        DurationMonths = policy.DurationMonths,
        Coverage = policy.Coverage,
        Terms = policy.Terms,
        IsActive = policy.IsActive
    };
}