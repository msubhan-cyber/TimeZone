using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class WatchSpecificationConfiguration : IEntityTypeConfiguration<WatchSpecification>
{
    public void Configure(EntityTypeBuilder<WatchSpecification> b)
    {
        b.ToTable("WatchSpecifications");
        b.HasKey(w => w.ProductId);                    // shared primary key

        b.HasOne(w => w.Product)
         .WithOne(p => p.Specification)
         .HasForeignKey<WatchSpecification>(w => w.ProductId)
         .OnDelete(DeleteBehavior.Cascade);

        b.Property(w => w.MovementType).HasMaxLength(30).IsRequired();
        b.Property(w => w.CaseMaterial).HasMaxLength(50);
        b.Property(w => w.StrapMaterial).HasMaxLength(50);
        b.Property(w => w.DialColor).HasMaxLength(30);
        b.Property(w => w.CaseDiameterMm).HasPrecision(4, 1);
        b.Property(w => w.WaterResistance).HasMaxLength(20);
        b.Property(w => w.GlassType).HasMaxLength(30);
        b.Property(w => w.Gender).HasConversion<byte>();
    }
}