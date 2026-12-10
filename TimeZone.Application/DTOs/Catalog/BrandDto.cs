using System;
using System.Collections.Generic;
using System.Text;

namespace TimeZone.Application.DTOs.Catalog
{
    public record BrandDto(int Id, string Name, string? LogoUrl, string? Description, bool IsActive);

}
