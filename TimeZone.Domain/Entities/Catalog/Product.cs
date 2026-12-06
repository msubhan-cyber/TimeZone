using TimeZone.Domain.Common;
using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Catalog;

public class Product : BaseEntity
{
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    public int? WarrantyPolicyId { get; set; }
    public WarrantyPolicy? WarrantyPolicy { get; set; }

    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public ProductType ProductType { get; set; }
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public WatchSpecification? Specification { get; set; }
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}