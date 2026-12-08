using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.AfterSales;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
{
    public void Configure(EntityTypeBuilder<ReturnItem> b)
    {
        b.ToTable("ReturnItems", t =>
            t.HasCheckConstraint("CK_ReturnItems_Quantity", "[Quantity] >= 1"));
        b.Property(i => i.Id).HasColumnName("ReturnItemId");

        b.HasOne(i => i.OrderItem)
         .WithMany(oi => oi.ReturnItems)
         .HasForeignKey(i => i.OrderItemId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}