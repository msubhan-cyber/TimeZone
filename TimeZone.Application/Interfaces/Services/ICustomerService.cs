using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Application.Common;
using TimeZone.Application.DTOs.Users;

namespace TimeZone.Application.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<ProfileDto?> GetProfileAsync(string userId);
        Task<Result> UpdateProfileAsync(string userId, string fullName, string? phone);
        Task<Result<int>> AddAddressAsync(string userId, AddressDto dto);
        Task<Result> UpdateAddressAsync(string userId, AddressDto dto);
        Task<Result> DeleteAddressAsync(string userId, int addressId);
        Task<PagedResult<CustomerDto>> GetCustomersAsync(string? search, int page, int pageSize);
        Task<Result> SetActiveAsync(string userId, bool isActive);
    }
}
