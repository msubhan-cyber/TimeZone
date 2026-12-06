using TimeZone.Domain.Common;

namespace TimeZone.Domain.Entities.Catalog;

public class WarrantyPolicy : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public string Coverage { get; set; } = string.Empty;
    public string? Terms { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}