using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Infrastructure.Data.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> b)
    {
        b.ToTable("OrderStatusHistory");
        b.Property(h => h.Id).HasColumnName("HistoryId");

        b.Property(h => h.Status).HasConversion<byte>();
        b.Property(h => h.Remarks).HasMaxLength(250);

        b.HasOne(h => h.Order)
         .WithMany(o => o.StatusHistory)
         .HasForeignKey(h => h.OrderId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}