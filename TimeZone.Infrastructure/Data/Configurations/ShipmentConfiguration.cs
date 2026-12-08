using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> b)
    {
        b.ToTable("Shipments");
        b.Property(s => s.Id).HasColumnName("ShipmentId");

        b.Property(s => s.CourierName).HasMaxLength(100).IsRequired();
        b.Property(s => s.TrackingNumber).HasMaxLength(50);

        b.HasIndex(s => s.TrackingNumber)
         .IsUnique()
         .HasFilter("[TrackingNumber] IS NOT NULL");
    }
}