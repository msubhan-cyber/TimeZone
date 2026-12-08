using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Entities.Identity;

namespace TimeZone.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Identity
    public DbSet<Address> Addresses => Set<Address>();

    // Catalog
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<WatchSpecification> WatchSpecifications => Set<WatchSpecification>();
    public DbSet<WarrantyPolicy> WarrantyPolicies => Set<WarrantyPolicy>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // azka's DbSets (Carts, Orders, Payments...) 

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // must be first: it configures the Identity tables
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}