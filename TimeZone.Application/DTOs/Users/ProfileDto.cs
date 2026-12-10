using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Users
{
    public record ProfileDto(string Id, string FullName, string Email, string? PhoneNumber,
    IReadOnlyList<AddressDto> Addresses);
}
