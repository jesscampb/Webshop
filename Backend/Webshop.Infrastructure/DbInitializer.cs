using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // In development, ensure database is created from the model.
        // Migrations are not included in this repo, so use EnsureCreated to
        // create the schema if it does not exist.
        await db.Database.EnsureCreatedAsync(cancellationToken);

        // Desired seed products (add or keep in sync here)
        var seedProducts = new List<Product>
        {
            new Product { Name = "T-Shirt", Description = "Cotton tee", Price = 199.00m, Stock = 50 },
            new Product { Name = "Hoodie", Description = "Warm hoodie", Price = 499.00m, Stock = 30 },
            new Product { Name = "Mug", Description = "Coffee mug", Price = 99.00m, Stock = 100 },
            new Product { Name = "Baseball Cap", Description = "Adjustable cap", Price = 149.00m, Stock = 80 },
            new Product { Name = "Socks (3-pack)", Description = "Comfortable cotton socks", Price = 79.00m, Stock = 200 },
            new Product { Name = "Sticker Pack", Description = "Set of 10 stickers", Price = 39.00m, Stock = 300 },
            new Product { Name = "Notebook", Description = "A5 lined notebook", Price = 89.00m, Stock = 120 },
            new Product { Name = "Water Bottle", Description = "500ml stainless steel", Price = 199.00m, Stock = 150 },
            new Product { Name = "Backpack", Description = "15L daypack", Price = 699.00m, Stock = 40 },
            new Product { Name = "Poster", Description = "A2 art poster", Price = 59.00m, Stock = 75 },
            new Product { Name = "Phone Case", Description = "Slim protective case", Price = 129.00m, Stock = 90 },
            new Product { Name = "Beanie", Description = "Warm knit beanie", Price = 99.00m, Stock = 60 }
        };

        // Insert any missing products by name (idempotent)
        var existingNames = await db.Products
                                    .Select(p => p.Name)
                                    .ToListAsync(cancellationToken);

        var toAdd = seedProducts
            .Where(p => !existingNames
                .Any(n => string.Equals(n, p.Name, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (toAdd.Any())
        {
            db.Products.AddRange(toAdd);
            await db.SaveChangesAsync(cancellationToken);
        }

        // Seed discount codes
        var seedDiscountCodes = new List<DiscountCode>
        {
            new DiscountCode 
            { 
                Code = "WELCOME10", 
                DiscountPercent = 10m, 
                IsActive = true,
                MaxUses = 100
            },
            new DiscountCode 
            { 
                Code = "SAVE20", 
                DiscountPercent = 20m, 
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddMonths(3)
            },
            new DiscountCode 
            { 
                Code = "FREESHIP", 
                DiscountFixedAmount = 50m, 
                IsActive = true
            },
            new DiscountCode 
            { 
                Code = "EXPIRED", 
                DiscountPercent = 50m, 
                IsActive = false,
                ValidUntil = DateTime.UtcNow.AddDays(-1)
            }
        };

        var existingCodes = await db.DiscountCodes
            .Select(dc => dc.Code)
            .ToListAsync(cancellationToken);

        var codesToAdd = seedDiscountCodes
            .Where(dc => !existingCodes.Any(c => string.Equals(c, dc.Code, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (codesToAdd.Any())
        {
            db.DiscountCodes.AddRange(codesToAdd);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}


