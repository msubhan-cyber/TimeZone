using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> b)
    {
        b.ToTable("StockMovements");
        b.Property(m => m.Id).HasColumnName("StockMovementId");

        b.Property(m => m.MovementType).HasConversion<byte>();
        b.Property(m => m.Note).HasMaxLength(250);

        b.HasOne(m => m.Order)
         .WithMany(o => o.StockMovements)
         .HasForeignKey(m => m.OrderId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}