using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Catalog
{
    public record CategoryDto(int Id, string Name, string? Description, bool IsActive);

}
