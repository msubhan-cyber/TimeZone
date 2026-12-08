using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("OrderItems", t =>
            t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] >= 1"));
        b.Property(oi => oi.Id).HasColumnName("OrderItemId");

        b.Property(oi => oi.ProductName).HasMaxLength(150).IsRequired();
        b.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        b.Property(oi => oi.LineTotal).HasPrecision(18, 2);

        b.HasOne(oi => oi.Order)
         .WithMany(o => o.OrderItems)
         .HasForeignKey(oi => oi.OrderId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(oi => oi.Product)
         .WithMany()
         .HasForeignKey(oi => oi.ProductId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}