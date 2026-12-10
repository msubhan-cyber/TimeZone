using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Users
{
    public record AddressDto(int Id, string RecipientName, string Phone, string AddressLine,
    string City, string? Province, string? PostalCode, bool IsDefault);
}
