using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Users
{
    public record CustomerDto(string Id, string FullName, string Email, string? PhoneNumber,
    bool IsActive, DateTime CreatedAt);
}
