using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> b)
    {
        b.ToTable("ProductImages");
        b.Property(i => i.Id).HasColumnName("ImageId");

        b.Property(i => i.ImageUrl).HasMaxLength(300).IsRequired();
    }
}