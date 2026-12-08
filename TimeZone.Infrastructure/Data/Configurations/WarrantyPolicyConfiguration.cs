using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeZone.Domain.Entities.Catalog;

namespace TimeZone.Infrastructure.Data.Configurations;

public class WarrantyPolicyConfiguration : IEntityTypeConfiguration<WarrantyPolicy>
{
    public void Configure(EntityTypeBuilder<WarrantyPolicy> b)
    {
        b.ToTable("WarrantyPolicies", t =>
            t.HasCheckConstraint("CK_WarrantyPolicies_DurationMonths", "[DurationMonths] > 0"));
        b.Property(w => w.Id).HasColumnName("WarrantyPolicyId");

        b.Property(w => w.Name).HasMaxLength(100).IsRequired();
        b.Property(w => w.Coverage).HasMaxLength(1000).IsRequired();
        // Terms is string? with no length, so EF creates nvarchar(max), as in the ERD

        b.HasMany(w => w.Products)
         .WithOne(p => p.WarrantyPolicy)
         .HasForeignKey(p => p.WarrantyPolicyId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}