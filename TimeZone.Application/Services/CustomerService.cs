using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Users;
using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Application.Services;

public class CustomerService : ICustomerService
{
    public Task<ProfileDto?> GetProfileAsync(string userId)
        => throw new NotImplementedException();

    public Task<Result> UpdateProfileAsync(string userId, string fullName, string? phone)
        => throw new NotImplementedException();

    public Task<Result<int>> AddAddressAsync(string userId, AddressDto dto)
        => throw new NotImplementedException();

    public Task<Result> UpdateAddressAsync(string userId, AddressDto dto)
        => throw new NotImplementedException();

    public Task<Result> DeleteAddressAsync(string userId, int addressId)
        => throw new NotImplementedException();

    public Task<PagedResult<CustomerDto>> GetCustomersAsync(string? search, int page, int pageSize)
        => throw new NotImplementedException();

    public Task<Result> SetActiveAsync(string userId, bool isActive)
        => throw new NotImplementedException();
}