using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Users;
using TimeZone.Application.Interfaces.Repositories;
using TimeZone.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using TimeZone.Domain.Constants;
using TimeZone.Domain.Entities.Identity;

namespace TimeZone.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    private IGenericRepository<ApplicationUser> Users => _uow.Repository<ApplicationUser>();
    private IGenericRepository<Address> Addresses => _uow.Repository<Address>();

    private static AddressDto ToDto(Address a) =>
        new(a.Id, a.RecipientName, a.Phone, a.AddressLine, a.City, a.Province, a.PostalCode, a.IsDefault);

    // ---------- Profile ----------

    public async Task<ProfileDto?> GetProfileAsync(string userId)
    {
        var user = await Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return null;

        var addresses = await Addresses.FindAsync(a => a.UserId == userId);
        var addressDtos = addresses
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => a.Id)
            .Select(ToDto)
            .ToList();

        return new ProfileDto(user.Id, user.FullName, user.Email ?? string.Empty, user.PhoneNumber, addressDtos);
    }

    public async Task<Result> UpdateProfileAsync(string userId, string fullName, string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return Result.Failure("Full name is required.");

        var user = await Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return Result.Failure("User not found.");

        user.FullName = fullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

        Users.Update(user);
        await _uow.SaveChangesAsync();
        return Result.Success();
    }

    // ---------- Addresses ----------

    public async Task<Result<int>> AddAddressAsync(string userId, AddressDto dto)
    {
        var existing = await Addresses.FindAsync(a => a.UserId == userId);

        var address = new Address
        {
            UserId = userId,
            RecipientName = dto.RecipientName.Trim(),
            Phone = dto.Phone.Trim(),
            AddressLine = dto.AddressLine.Trim(),
            City = dto.City.Trim(),
            Province = string.IsNullOrWhiteSpace(dto.Province) ? null : dto.Province.Trim(),
            PostalCode = string.IsNullOrWhiteSpace(dto.PostalCode) ? null : dto.PostalCode.Trim(),
            IsDefault = dto.IsDefault || existing.Count == 0   // first address is always the default
        };

        if (address.IsDefault)
        {
            foreach (var other in existing.Where(a => a.IsDefault))
            {
                other.IsDefault = false;
                Addresses.Update(other);
            }
        }

        await Addresses.AddAsync(address);
        await _uow.SaveChangesAsync();
        return Result.Success(address.Id);
    }

    public async Task<Result> UpdateAddressAsync(string userId, AddressDto dto)
    {
        var address = await Addresses.FirstOrDefaultAsync(a => a.Id == dto.Id && a.UserId == userId);
        if (address is null)
            return Result.Failure("Address not found.");

        address.RecipientName = dto.RecipientName.Trim();
        address.Phone = dto.Phone.Trim();
        address.AddressLine = dto.AddressLine.Trim();
        address.City = dto.City.Trim();
        address.Province = string.IsNullOrWhiteSpace(dto.Province) ? null : dto.Province.Trim();
        address.PostalCode = string.IsNullOrWhiteSpace(dto.PostalCode) ? null : dto.PostalCode.Trim();

        if (dto.IsDefault && !address.IsDefault)
        {
            var others = await Addresses.FindAsync(a => a.UserId == userId && a.IsDefault && a.Id != address.Id);
            foreach (var other in others)
            {
                other.IsDefault = false;
                Addresses.Update(other);
            }
            address.IsDefault = true;
        }

        Addresses.Update(address);
        await _uow.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> DeleteAddressAsync(string userId, int addressId)
    {
        var address = await Addresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
        if (address is null)
            return Result.Failure("Address not found.");

        var wasDefault = address.IsDefault;
        Addresses.Remove(address);

        if (wasDefault)
        {
            var remaining = await Addresses.FindAsync(a => a.UserId == userId && a.Id != addressId);
            var next = remaining.OrderBy(a => a.Id).FirstOrDefault();
            if (next is not null)
            {
                next.IsDefault = true;
                Addresses.Update(next);
            }
        }

        await _uow.SaveChangesAsync();
        return Result.Success();
    }

    // ---------- Admin: customers ----------

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var term = search?.Trim().ToLower();

        var users = string.IsNullOrEmpty(term)
            ? await Users.GetAllAsync()
            : await Users.FindAsync(u =>
                u.FullName.ToLower().Contains(term) ||
                (u.Email != null && u.Email.ToLower().Contains(term)));

        var adminRole = await _uow.Repository<IdentityRole>().FirstOrDefaultAsync(r => r.Name == RoleNames.Admin);

        if (adminRole is not null)
        {
            var adminIds = (await _uow.Repository<IdentityUserRole<string>>().FindAsync(ur => ur.RoleId == adminRole.Id))
                .Select(ur => ur.UserId)
                .ToHashSet();

            users = users.Where(u => !adminIds.Contains(u.Id)).ToList();
        }

        var total = users.Count;

        var items = users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new CustomerDto(u.Id, u.FullName, u.Email ?? string.Empty, u.PhoneNumber, u.IsActive, u.CreatedAt))
            .ToList();

        return new PagedResult<CustomerDto>(items, total, page, pageSize);
    }

    public async Task<Result> SetActiveAsync(string userId, bool isActive)
    {
        var user = await Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return Result.Failure("User not found.");

        user.IsActive = isActive;
        Users.Update(user);
        await _uow.SaveChangesAsync();
        return Result.Success();
    }
}