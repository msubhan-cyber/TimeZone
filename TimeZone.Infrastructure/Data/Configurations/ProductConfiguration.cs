using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products", t =>
        {
            t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0");
            t.HasCheckConstraint("CK_Products_DiscountPrice",
                "[DiscountPrice] IS NULL OR [DiscountPrice] < [Price]");
            t.HasCheckConstraint("CK_Products_StockQuantity", "[StockQuantity] >= 0");
        });
        b.Property(p => p.Id).HasColumnName("ProductId");

        b.Property(p => p.Name).HasMaxLength(150).IsRequired();
        b.HasIndex(p => p.Name);                       // speeds up search (FR-08)

        b.Property(p => p.SKU).HasMaxLength(50).IsRequired();
        b.HasIndex(p => p.SKU).IsUnique();

        b.Property(p => p.ProductType).HasConversion<byte>();   // tinyint

        b.Property(p => p.Price).HasPrecision(18, 2);
        b.Property(p => p.DiscountPrice).HasPrecision(18, 2);
        b.Property(p => p.IsActive).HasDefaultValue(true);
        // Description has no length, so it becomes nvarchar(max)

        b.HasMany(p => p.Images)
         .WithOne(i => i.Product)
         .HasForeignKey(i => i.ProductId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(p => p.StockMovements)
         .WithOne(m => m.Product)
         .HasForeignKey(m => m.ProductId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}