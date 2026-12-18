using Microsoft.EntityFrameworkCore;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Web.Seed;

public static class ProductImageSeeder
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        var folder = Path.Combine(env.WebRootPath, "images", "products");
        if (!Directory.Exists(folder))
            return;

        var files = Directory.GetFiles(folder)
            .Where(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .GroupBy(f => Path.GetFileNameWithoutExtension(f), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => Path.GetFileName(g.First()), StringComparer.OrdinalIgnoreCase);

        if (files.Count == 0)
            return;

        var productsWithoutImages = await db.Products
            .Where(p => !p.Images.Any())
            .ToListAsync();

        var added = false;

        foreach (var product in productsWithoutImages)
        {
            if (!files.TryGetValue(product.Name.Trim(), out var fileName))
                continue;

            db.ProductImages.Add(new ProductImage
            {
                ProductId = product.Id,
                ImageUrl = $"/images/products/{fileName}",
                IsPrimary = true,
                SortOrder = 0
            });

            added = true;
        }

        if (added)
            await db.SaveChangesAsync();
    }
}
