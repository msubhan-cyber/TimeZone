using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.Property(o => o.Id).HasColumnName("OrderId");

        b.Property(o => o.OrderNumber).HasMaxLength(20).IsRequired();
        b.HasIndex(o => o.OrderNumber).IsUnique();

        b.Property(o => o.UserId).HasMaxLength(450).IsRequired();
        b.Property(o => o.Status).HasConversion<byte>();
        b.Property(o => o.PaymentMethod).HasConversion<byte>();

        b.Property(o => o.SubTotal).HasPrecision(18, 2);
        b.Property(o => o.DiscountAmount).HasPrecision(18, 2);
        b.Property(o => o.DeliveryCharge).HasPrecision(18, 2);
        b.Property(o => o.TotalAmount).HasPrecision(18, 2);

        b.Property(o => o.ShipName).HasMaxLength(100).IsRequired();
        b.Property(o => o.ShipPhone).HasMaxLength(20).IsRequired();
        b.Property(o => o.ShipAddress).HasMaxLength(250).IsRequired();
        b.Property(o => o.ShipCity).HasMaxLength(80).IsRequired();
        b.Property(o => o.ShipPostalCode).HasMaxLength(20);

        b.HasOne(o => o.User)
         .WithMany()
         .HasForeignKey(o => o.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(o => o.Shipment)
         .WithOne(s => s.Order)
         .HasForeignKey<Shipment>(s => s.OrderId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(o => o.StockMovements)
         .WithOne()
         .HasForeignKey(m => m.OrderId)
         .IsRequired(false)
         .OnDelete(DeleteBehavior.Restrict);
    }
}