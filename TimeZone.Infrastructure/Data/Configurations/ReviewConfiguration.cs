using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Infrastructure.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> b)
    {
        b.ToTable("Reviews", t =>
            t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));
        b.Property(r => r.Id).HasColumnName("ReviewId");

        b.Property(r => r.UserId).HasMaxLength(450).IsRequired();
        b.Property(r => r.Comment).HasMaxLength(1000);
        b.Property(r => r.Status).HasConversion<byte>();

        b.HasOne(r => r.Product)
         .WithMany()
         .HasForeignKey(r => r.ProductId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(r => r.User)
         .WithMany()
         .HasForeignKey(r => r.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(r => r.OrderItem)
         .WithOne(oi => oi.Review)
         .HasForeignKey<Review>(r => r.OrderItemId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}