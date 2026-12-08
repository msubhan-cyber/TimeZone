using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Identity;

namespace TimeZone.Infrastructure.Data.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> b)
    {
        b.ToTable("Addresses");
        b.Property(a => a.Id).HasColumnName("AddressId");

        b.Property(a => a.RecipientName).HasMaxLength(100).IsRequired();
        b.Property(a => a.Phone).HasMaxLength(20).IsRequired();
        b.Property(a => a.AddressLine).HasMaxLength(250).IsRequired();
        b.Property(a => a.City).HasMaxLength(80).IsRequired();
        b.Property(a => a.Province).HasMaxLength(80);
        b.Property(a => a.PostalCode).HasMaxLength(20);

        b.HasOne(a => a.User)
         .WithMany(u => u.Addresses)
         .HasForeignKey(a => a.UserId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}