using System;
using System.Collections.Generic;
using System.Text;
using TimeZone.Domain.Enums;

namespace TimeZone.Application.DTOs.Catalog
{
    // Admin create/edit form: product fields + watch specification fields
    public class ProductFormDto
    {
        public int? Id { get; set; }               // null = create
        public string Name { get; set; } = "";
        public string SKU { get; set; } = "";
        public ProductType ProductType { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public int? WarrantyPolicyId { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }     // opening stock, used on create only
        public int LowStockThreshold { get; set; }
        public bool IsActive { get; set; } = true;
        public List<int> RemoveImageIds { get; set; } = new();

        // WatchSpecification (only for ProductType.Watch)
        public string? MovementType { get; set; }
        public string? CaseMaterial { get; set; }
        public string? StrapMaterial { get; set; }
        public string? DialColor { get; set; }
        public decimal? CaseDiameterMm { get; set; }
        public string? WaterResistance { get; set; }
        public string? GlassType { get; set; }
        public Gender? Gender { get; set; }
    }
}
