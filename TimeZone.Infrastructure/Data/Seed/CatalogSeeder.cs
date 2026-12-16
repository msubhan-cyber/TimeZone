
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimeZone.Application.Interfaces.Services;
using TimeZone.Domain.Entities.Catalog;
using TimeZone.Domain.Enums;
using TimeZone.Infrastructure.Data;

namespace TimeZone.Infrastructure.Data.Seed;

public static class CatalogSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var inventory = scope.ServiceProvider
            .GetRequiredService<IInventoryService>();

        // 1. Categories
        var categories = new[]
        {
            new Category { Name = "Men's Watches", Description = "Watches designed for men." },
            new Category { Name = "Women's Watches", Description = "Watches designed for women." },
            new Category { Name = "Accessories", Description = "Watch accessories and essentials." }
        };

        foreach (var category in categories)
        {
            if (!await db.Categories.AnyAsync(c => c.Name == category.Name))
                db.Categories.Add(category);
        }

        await db.SaveChangesAsync();

        // 2. Brands
        var brands = new[]
        {
            new Brand { Name = "Casio", Description = "Japanese watch brand." },
            new Brand { Name = "Seiko", Description = "Japanese watch manufacturer." },
            new Brand { Name = "Citizen", Description = "Japanese watch manufacturer." },
            new Brand { Name = "Fossil", Description = "Fashion accessories and watches." },
            new Brand { Name = "Timex", Description = "American watch brand." }
        };

        foreach (var brand in brands)
        {
            if (!await db.Brands.AnyAsync(b => b.Name == brand.Name))
                db.Brands.Add(brand);
        }

        await db.SaveChangesAsync();

        // 3. Load category and brand records
        var men = await db.Categories.SingleAsync(c => c.Name == "Men's Watches");
        var women = await db.Categories.SingleAsync(c => c.Name == "Women's Watches");
        var accessories = await db.Categories.SingleAsync(c => c.Name == "Accessories");

        var casio = await db.Brands.SingleAsync(b => b.Name == "Casio");
        var seiko = await db.Brands.SingleAsync(b => b.Name == "Seiko");
        var citizen = await db.Brands.SingleAsync(b => b.Name == "Citizen");
        var fossil = await db.Brands.SingleAsync(b => b.Name == "Fossil");
        var timex = await db.Brands.SingleAsync(b => b.Name == "Timex");

        // 4. Sample products
        var products = new[]
        {
            new Product
            {
                Name = "Casio G-Shock Digital Watch",
                SKU = "TZ-CAS-001",
                ProductType = ProductType.Watch,
                CategoryId = men.Id,
                BrandId = casio.Id,
                Price = 28500,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A durable digital watch with a sporty design.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Resin",
                    StrapMaterial = "Resin",
                    DialColor = "Black",
                    CaseDiameterMm = 45,
                    WaterResistance = "200m",
                    GlassType = "Mineral",
                    Gender = Gender.Men
                }
            },
            new Product
            {
                Name = "Seiko Classic Automatic Watch",
                SKU = "TZ-SEI-001",
                ProductType = ProductType.Watch,
                CategoryId = men.Id,
                BrandId = seiko.Id,
                Price = 85000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A classic automatic watch with timeless styling.",
                Specification = new WatchSpecification
                {
                    MovementType = "Automatic",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Stainless Steel",
                    DialColor = "Blue",
                    CaseDiameterMm = 40,
                    WaterResistance = "100m",
                    GlassType = "Hardlex",
                    Gender = Gender.Men
                }
            },
            new Product
            {
                Name = "Citizen Eco-Drive Men's Watch",
                SKU = "TZ-CIT-001",
                ProductType = ProductType.Watch,
                CategoryId = men.Id,
                BrandId = citizen.Id,
                Price = 65000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A solar-powered watch with a modern design.",
                Specification = new WatchSpecification
                {
                    MovementType = "Eco-Drive",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Leather",
                    DialColor = "Black",
                    CaseDiameterMm = 42,
                    WaterResistance = "100m",
                    GlassType = "Mineral",
                    Gender = Gender.Men
                }
            },
            new Product
            {
                Name = "Fossil Grant Chronograph",
                SKU = "TZ-FOS-001",
                ProductType = ProductType.Watch,
                CategoryId = men.Id,
                BrandId = fossil.Id,
                Price = 42000,
                DiscountPrice = 39000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A stylish chronograph watch for everyday wear.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Leather",
                    DialColor = "White",
                    CaseDiameterMm = 44,
                    WaterResistance = "50m",
                    GlassType = "Mineral",
                    Gender = Gender.Men
                }
            },
            new Product
            {
                Name = "Timex Women's Classic Watch",
                SKU = "TZ-TIM-001",
                ProductType = ProductType.Watch,
                CategoryId = women.Id,
                BrandId = timex.Id,
                Price = 32000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "An elegant everyday watch with a minimalist dial.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Leather",
                    DialColor = "White",
                    CaseDiameterMm = 32,
                    WaterResistance = "30m",
                    GlassType = "Mineral",
                    Gender = Gender.Women
                }
            },
            new Product
            {
                Name = "Casio Women's Analog Watch",
                SKU = "TZ-CAS-002",
                ProductType = ProductType.Watch,
                CategoryId = women.Id,
                BrandId = casio.Id,
                Price = 22000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A simple and versatile analog watch.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Stainless Steel",
                    DialColor = "Silver",
                    CaseDiameterMm = 28,
                    WaterResistance = "50m",
                    GlassType = "Mineral",
                    Gender = Gender.Women
                }
            },
            new Product
            {
                Name = "Fossil Women's Rose Gold Watch",
                SKU = "TZ-FOS-002",
                ProductType = ProductType.Watch,
                CategoryId = women.Id,
                BrandId = fossil.Id,
                Price = 48000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A rose gold finish watch with an elegant appearance.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Stainless Steel",
                    DialColor = "Rose Gold",
                    CaseDiameterMm = 34,
                    WaterResistance = "50m",
                    GlassType = "Mineral",
                    Gender = Gender.Women
                }
            },
            new Product
            {
                Name = "Seiko Unisex Minimal Watch",
                SKU = "TZ-SEI-002",
                ProductType = ProductType.Watch,
                CategoryId = men.Id,
                BrandId = seiko.Id,
                Price = 55000,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A minimalist watch suitable for everyday use.",
                Specification = new WatchSpecification
                {
                    MovementType = "Quartz",
                    CaseMaterial = "Stainless Steel",
                    StrapMaterial = "Leather",
                    DialColor = "Black",
                    CaseDiameterMm = 38,
                    WaterResistance = "50m",
                    GlassType = "Sapphire",
                    Gender = Gender.Unisex
                }
            },
            new Product
            {
                Name = "Leather Watch Strap",
                SKU = "TZ-ACC-001",
                ProductType = ProductType.Accessory,
                CategoryId = accessories.Id,
                BrandId = fossil.Id,
                Price = 4500,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A replacement leather watch strap."
            },
            new Product
            {
                Name = "Stainless Steel Watch Bracelet",
                SKU = "TZ-ACC-002",
                ProductType = ProductType.Accessory,
                CategoryId = accessories.Id,
                BrandId = casio.Id,
                Price = 6500,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A stainless steel replacement bracelet."
            },
            new Product
            {
                Name = "Watch Storage Box",
                SKU = "TZ-ACC-003",
                ProductType = ProductType.Accessory,
                CategoryId = accessories.Id,
                BrandId = timex.Id,
                Price = 8500,
                StockQuantity = 0,
                LowStockThreshold = 5,
                Description = "A storage box for keeping watches organized."
            }
        };

        // 5. Insert products that do not already exist
        foreach (var product in products)
        {
            if (await db.Products.AnyAsync(p => p.SKU == product.SKU))
                continue;

            db.Products.Add(product);
        }

        await db.SaveChangesAsync();

        // 6. Add opening stock through InventoryService
        var openingStock = new Dictionary<string, int>
        {
            ["TZ-CAS-001"] = 10,
            ["TZ-SEI-001"] = 8,
            ["TZ-CIT-001"] = 7,
            ["TZ-FOS-001"] = 6,
            ["TZ-TIM-001"] = 8,
            ["TZ-CAS-002"] = 10,
            ["TZ-FOS-002"] = 5,
            ["TZ-SEI-002"] = 6,
            ["TZ-ACC-001"] = 15,
            ["TZ-ACC-002"] = 12,
            ["TZ-ACC-003"] = 10
        };

        foreach (var item in openingStock)
        {
            var product = await db.Products
                .SingleAsync(p => p.SKU == item.Key);

            // Do not add opening stock again on application restart.
            if (await db.StockMovements.AnyAsync(m =>
                m.ProductId == product.Id &&
                m.Note == "Opening stock"))
            {
                continue;
            }

            var result = await inventory.AddStockAsync(
                product.Id,
                item.Value,
                "Opening stock");

            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Could not seed stock for {product.SKU}: {result.Error}");
        }
    }
}
