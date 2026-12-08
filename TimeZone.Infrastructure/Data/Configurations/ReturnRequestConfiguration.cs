using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.AfterSales;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> b)
    {
        b.ToTable("ReturnRequests");
        b.Property(r => r.Id).HasColumnName("ReturnRequestId");

        b.Property(r => r.ReturnNumber).HasMaxLength(20).IsRequired();
        b.HasIndex(r => r.ReturnNumber).IsUnique();

        b.Property(r => r.Reason).HasMaxLength(500).IsRequired();
        b.Property(r => r.AdminRemarks).HasMaxLength(500);
        b.Property(r => r.RefundAmount).HasPrecision(18, 2);
        b.Property(r => r.Status).HasConversion<byte>();
        b.Property(r => r.RefundStatus).HasConversion<byte>();

        b.HasOne(r => r.Order)
         .WithMany(o => o.ReturnRequests)
         .HasForeignKey(r => r.OrderId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(r => r.Items)
         .WithOne(i => i.ReturnRequest)
         .HasForeignKey(i => i.ReturnRequestId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}