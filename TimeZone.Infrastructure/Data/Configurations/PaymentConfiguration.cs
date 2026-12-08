using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Orders;

namespace TimeZone.Infrastructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.ToTable("Payments");
        b.Property(p => p.Id).HasColumnName("PaymentId");

        b.Property(p => p.Method).HasConversion<byte>();
        b.Property(p => p.Status).HasConversion<byte>();
        b.Property(p => p.Amount).HasPrecision(18, 2);
        b.Property(p => p.TransactionRef).HasMaxLength(100);

        b.HasIndex(p => p.TransactionRef)
         .IsUnique()
         .HasFilter("[TransactionRef] IS NOT NULL");

        b.HasOne(p => p.Order)
         .WithMany(o => o.Payments)
         .HasForeignKey(p => p.OrderId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}