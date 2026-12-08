using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.AfterSales;

namespace TimeZone.Infrastructure.Data.Configurations;

public class WarrantyConfiguration : IEntityTypeConfiguration<Warranty>
{
    public void Configure(EntityTypeBuilder<Warranty> b)
    {
        b.ToTable("Warranties");
        b.Property(w => w.Id).HasColumnName("WarrantyId");

        b.Property(w => w.WarrantyNumber).HasMaxLength(30).IsRequired();
        b.HasIndex(w => w.WarrantyNumber).IsUnique();

        b.Property(w => w.Status).HasConversion<byte>();

        b.HasOne(w => w.OrderItem)
         .WithOne(oi => oi.Warranty)
         .HasForeignKey<Warranty>(w => w.OrderItemId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(w => w.WarrantyPolicy)
         .WithMany()
         .HasForeignKey(w => w.WarrantyPolicyId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}