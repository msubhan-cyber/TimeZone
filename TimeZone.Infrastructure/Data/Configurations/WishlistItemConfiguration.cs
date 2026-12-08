using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Infrastructure.Data.Configurations;

public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<WishlistItem> b)
    {
        b.ToTable("WishlistItems");
        b.Property(w => w.Id).HasColumnName("WishlistItemId");

        b.Property(w => w.UserId).HasMaxLength(450).IsRequired();
        b.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();

        b.HasOne(w => w.User)
         .WithMany()
         .HasForeignKey(w => w.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(w => w.Product)
         .WithMany()
         .HasForeignKey(w => w.ProductId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}