using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.Entities;
using Webshop.Infrastructure;

namespace Webshop.Infrastructure.UnitTests;

[Trait("Category", "Unit")]
public class DbInitializerTests : IAsyncLifetime
{
    private IServiceProvider? _services;

    public Task InitializeAsync()
    {
        // Each test gets a fresh service provider with a unique in-memory database
        var dbName = $"TestDb_{Guid.NewGuid()}";
        var services = new ServiceCollection();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(dbName));
        _services = services.BuildServiceProvider();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        if (_services is IDisposable disposable)
        {
            disposable.Dispose();
        }
        await Task.CompletedTask;
    }

    #region InitializeAsync - Products

    [Fact]
    public async Task InitializeAsync_SeedsAllProducts_WhenDatabaseIsEmpty()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await db.Products.ToListAsync();

        Assert.Equal(12, products.Count);
        Assert.Contains(products, p => p.Name == "T-Shirt");
        Assert.Contains(products, p => p.Name == "Hoodie");
        Assert.Contains(products, p => p.Name == "Mug");
        Assert.Contains(products, p => p.Name == "Baseball Cap");
        Assert.Contains(products, p => p.Name == "Socks (3-pack)");
        Assert.Contains(products, p => p.Name == "Sticker Pack");
        Assert.Contains(products, p => p.Name == "Notebook");
        Assert.Contains(products, p => p.Name == "Water Bottle");
        Assert.Contains(products, p => p.Name == "Backpack");
        Assert.Contains(products, p => p.Name == "Poster");
        Assert.Contains(products, p => p.Name == "Phone Case");
        Assert.Contains(products, p => p.Name == "Beanie");
    }

    [Fact]
    public async Task InitializeAsync_SeedsProductsWithCorrectPrices()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var tshirt = await db.Products.FirstAsync(p => p.Name == "T-Shirt");
        Assert.Equal(199.00m, tshirt.Price);
        
        var hoodie = await db.Products.FirstAsync(p => p.Name == "Hoodie");
        Assert.Equal(499.00m, hoodie.Price);
        
        var backpack = await db.Products.FirstAsync(p => p.Name == "Backpack");
        Assert.Equal(699.00m, backpack.Price);
    }

    [Fact]
    public async Task InitializeAsync_SeedsProductsWithCorrectStock()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var tshirt = await db.Products.FirstAsync(p => p.Name == "T-Shirt");
        Assert.Equal(50, tshirt.Stock);
        
        var stickerPack = await db.Products.FirstAsync(p => p.Name == "Sticker Pack");
        Assert.Equal(300, stickerPack.Stock);
        
        var backpack = await db.Products.FirstAsync(p => p.Name == "Backpack");
        Assert.Equal(40, backpack.Stock);
    }

    [Fact]
    public async Task InitializeAsync_SeedsProductsWithDescriptions()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var tshirt = await db.Products.FirstAsync(p => p.Name == "T-Shirt");
        Assert.Equal("Cotton tee", tshirt.Description);
        
        var waterBottle = await db.Products.FirstAsync(p => p.Name == "Water Bottle");
        Assert.Equal("500ml stainless steel", waterBottle.Description);
    }

    [Fact]
    public async Task InitializeAsync_IsIdempotent_DoesNotDuplicateProducts()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);
        await DbInitializer.InitializeAsync(services); // Run twice

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await assertDb.Products.ToListAsync();

        Assert.Equal(12, products.Count);
        Assert.Single(products, p => p.Name == "T-Shirt");
        Assert.Single(products, p => p.Name == "Hoodie");
    }

    [Fact]
    public async Task InitializeAsync_AddsOnlyMissingProducts_WhenSomeExist()
    {
        // Arrange
        var services = _services!;
        
        // Pre-seed some products
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.Products.Add(new Product { Name = "T-Shirt", Description = "Existing", Price = 100m, Stock = 10 });
            db.Products.Add(new Product { Name = "Hoodie", Description = "Existing", Price = 200m, Stock = 20 });
            await db.SaveChangesAsync();
        }

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await assertDb.Products.ToListAsync();

        Assert.Equal(12, products.Count); // All 12 products should exist
        
        // Original seeded products should remain unchanged
        var tshirt = await assertDb.Products.FirstAsync(p => p.Name == "T-Shirt");
        Assert.Equal("Existing", tshirt.Description);
        Assert.Equal(100m, tshirt.Price);
    }

    [Fact]
    public async Task InitializeAsync_ProductNameComparison_IsCaseInsensitive()
    {
        // Arrange
        var services = _services!;
        
        // Pre-seed with different case
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.Products.Add(new Product { Name = "t-shirt", Description = "Existing", Price = 100m, Stock = 10 });
            await db.SaveChangesAsync();
        }

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await assertDb.Products.Where(p => p.Name.ToLower() == "t-shirt").ToListAsync();

        Assert.Single(products); // Should not duplicate
    }

    #endregion

    #region InitializeAsync - Discount Codes

    [Fact]
    public async Task InitializeAsync_SeedsAllDiscountCodes_WhenDatabaseIsEmpty()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var discountCodes = await db.DiscountCodes.ToListAsync();

        Assert.Equal(4, discountCodes.Count);
        Assert.Contains(discountCodes, dc => dc.Code == "WELCOME10");
        Assert.Contains(discountCodes, dc => dc.Code == "SAVE20");
        Assert.Contains(discountCodes, dc => dc.Code == "FREESHIP");
        Assert.Contains(discountCodes, dc => dc.Code == "EXPIRED");
    }

    [Fact]
    public async Task InitializeAsync_SeedsDiscountCodesWithCorrectValues()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var welcome10 = await db.DiscountCodes.FirstAsync(dc => dc.Code == "WELCOME10");
        Assert.Equal(10m, welcome10.DiscountPercent);
        Assert.True(welcome10.IsActive);
        Assert.Equal(100, welcome10.MaxUses);
        
        var save20 = await db.DiscountCodes.FirstAsync(dc => dc.Code == "SAVE20");
        Assert.Equal(20m, save20.DiscountPercent);
        Assert.True(save20.IsActive);
        Assert.NotNull(save20.ValidUntil);
        
        var freeship = await db.DiscountCodes.FirstAsync(dc => dc.Code == "FREESHIP");
        Assert.Equal(50m, freeship.DiscountFixedAmount);
        Assert.True(freeship.IsActive);
        
        var expired = await db.DiscountCodes.FirstAsync(dc => dc.Code == "EXPIRED");
        Assert.Equal(50m, expired.DiscountPercent);
        Assert.False(expired.IsActive);
        Assert.NotNull(expired.ValidUntil);
    }

    [Fact]
    public async Task InitializeAsync_IsIdempotent_DoesNotDuplicateDiscountCodes()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);
        await DbInitializer.InitializeAsync(services); // Run twice

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var discountCodes = await assertDb.DiscountCodes.ToListAsync();

        Assert.Equal(4, discountCodes.Count);
        Assert.Single(discountCodes, dc => dc.Code == "WELCOME10");
        Assert.Single(discountCodes, dc => dc.Code == "SAVE20");
    }

    [Fact]
    public async Task InitializeAsync_AddsOnlyMissingDiscountCodes_WhenSomeExist()
    {
        // Arrange
        var services = _services!;
        
        // Pre-seed some discount codes
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.DiscountCodes.Add(new DiscountCode 
            { 
                Code = "WELCOME10", 
                DiscountPercent = 5m, 
                IsActive = false 
            });
            await db.SaveChangesAsync();
        }

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var discountCodes = await assertDb.DiscountCodes.ToListAsync();

        Assert.Equal(4, discountCodes.Count); // All 4 codes should exist
        
        // Original seeded code should remain unchanged
        var welcome10 = await assertDb.DiscountCodes.FirstAsync(dc => dc.Code == "WELCOME10");
        Assert.Equal(5m, welcome10.DiscountPercent);
        Assert.False(welcome10.IsActive);
    }

    [Fact]
    public async Task InitializeAsync_DiscountCodeComparison_IsCaseInsensitive()
    {
        // Arrange
        var services = _services!;
        
        // Pre-seed with different case
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.DiscountCodes.Add(new DiscountCode 
            { 
                Code = "welcome10", 
                DiscountPercent = 5m, 
                IsActive = false 
            });
            await db.SaveChangesAsync();
        }

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var codes = await assertDb.DiscountCodes.Where(dc => dc.Code.ToLower() == "welcome10").ToListAsync();

        Assert.Single(codes); // Should not duplicate
    }

    #endregion

    #region InitializeAsync - Database Creation

    [Fact]
    public async Task InitializeAsync_EnsuresDatabaseIsCreated()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var canConnect = await db.Database.CanConnectAsync();
        
        Assert.True(canConnect);
    }

    [Fact]
    public async Task InitializeAsync_CanBeCalledMultipleTimes_WithoutErrors()
    {
        // Arrange
        var services = _services!;

        // Act & Assert - Should not throw
        await DbInitializer.InitializeAsync(services);
        await DbInitializer.InitializeAsync(services);
        await DbInitializer.InitializeAsync(services);
        
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await db.Products.ToListAsync();
        var discountCodes = await db.DiscountCodes.ToListAsync();
        
        Assert.Equal(12, products.Count);
        Assert.Equal(4, discountCodes.Count);
    }

    #endregion

    #region InitializeAsync - Cancellation Token

    [Fact]
    public async Task InitializeAsync_RespectsCancellationToken()
    {
        // Arrange
        var services = _services!;
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await DbInitializer.InitializeAsync(services, cts.Token);
        });
    }

    [Fact]
    public async Task InitializeAsync_CompletesSuccessfully_WithValidCancellationToken()
    {
        // Arrange
        var services = _services!;
        var cts = new CancellationTokenSource();

        // Act
        await DbInitializer.InitializeAsync(services, cts.Token);

        // Assert
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var products = await db.Products.ToListAsync();
        var discountCodes = await db.DiscountCodes.ToListAsync();
        
        Assert.Equal(12, products.Count);
        Assert.Equal(4, discountCodes.Count);
    }

    #endregion

    #region InitializeAsync - Data Integrity

    [Fact]
    public async Task InitializeAsync_SeedsDataInCorrectOrder()
    {
        // Arrange
        var services = _services!;

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert - Both products and discount codes should be seeded
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var products = await db.Products.ToListAsync();
        var discountCodes = await db.DiscountCodes.ToListAsync();
        
        Assert.NotEmpty(products);
        Assert.NotEmpty(discountCodes);
    }

    [Fact]
    public async Task InitializeAsync_PreservesExistingData()
    {
        // Arrange
        var services = _services!;
        
        // Add custom data first
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            
            db.Products.Add(new Product 
            { 
                Name = "Custom Product", 
                Description = "User added", 
                Price = 999m, 
                Stock = 5 
            });
            
            db.DiscountCodes.Add(new DiscountCode 
            { 
                Code = "CUSTOM", 
                DiscountPercent = 15m, 
                IsActive = true 
            });
            
            await db.SaveChangesAsync();
        }

        // Act
        await DbInitializer.InitializeAsync(services);

        // Assert - Custom data should still exist
        using var assertScope = services.CreateScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        var customProduct = await assertDb.Products.FirstOrDefaultAsync(p => p.Name == "Custom Product");
        Assert.NotNull(customProduct);
        Assert.Equal("User added", customProduct.Description);
        
        var customCode = await assertDb.DiscountCodes.FirstOrDefaultAsync(dc => dc.Code == "CUSTOM");
        Assert.NotNull(customCode);
        Assert.Equal(15m, customCode.DiscountPercent);
    }

    #endregion
}

