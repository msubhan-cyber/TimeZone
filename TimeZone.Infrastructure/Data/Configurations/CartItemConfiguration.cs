using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Shopping;

namespace TimeZone.Infrastructure.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> b)
    {
        b.ToTable("CartItems", t =>
            t.HasCheckConstraint("CK_CartItems_Quantity", "[Quantity] >= 1"));
        b.Property(i => i.Id).HasColumnName("CartItemId");

        b.HasIndex(i => new { i.CartId, i.ProductId }).IsUnique();

        b.HasOne(i => i.Product)
         .WithMany()
         .HasForeignKey(i => i.ProductId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}