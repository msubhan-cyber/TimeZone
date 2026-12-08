using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> b)
    {
        b.ToTable("Brands");
        b.Property(x => x.Id).HasColumnName("BrandId");

        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Name).IsUnique();
        b.Property(x => x.LogoUrl).HasMaxLength(300);
        b.Property(x => x.Description).HasMaxLength(500);

        b.HasMany(x => x.Products)
         .WithOne(p => p.Brand)
         .HasForeignKey(p => p.BrandId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}