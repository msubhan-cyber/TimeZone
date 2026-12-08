using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Infrastructure.Data.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> b)
    {
        b.ToTable("Carts");
        b.Property(c => c.Id).HasColumnName("CartId");

        b.Property(c => c.UserId).HasMaxLength(450).IsRequired();
        b.HasIndex(c => c.UserId).IsUnique();

        b.HasOne(c => c.User)
         .WithMany()
         .HasForeignKey(c => c.UserId)
         .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(c => c.Items)
         .WithOne(i => i.Cart)
         .HasForeignKey(i => i.CartId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}