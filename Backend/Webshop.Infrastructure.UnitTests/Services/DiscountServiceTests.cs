using Microsoft.EntityFrameworkCore;
using Webshop.Core.Entities;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class DiscountServiceTests
{
    private ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new ApplicationDbContext(options);
    }

    private DiscountCode CreateValidPercentageDiscount()
    {
        return new DiscountCode
        {
            Id = 1,
            Code = "SAVE20",
            DiscountPercent = 20,
            DiscountFixedAmount = null,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(30),
            MaxUses = 100,
            TimesUsed = 0,
            IsActive = true
        };
    }

    private DiscountCode CreateValidFixedDiscount()
    {
        return new DiscountCode
        {
            Id = 2,
            Code = "FIXED50",
            DiscountPercent = 0,
            DiscountFixedAmount = 50m,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(30),
            MaxUses = null,
            TimesUsed = 0,
            IsActive = true
        };
    }

    [Fact]
    public async Task ApplyDiscountAsync_AppliesPercentageDiscount_WhenValidCodeProvided()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);
        var subtotal = 1000m;

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", subtotal);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount); // 20% of 1000
        Assert.Null(result.ErrorMessage);
        Assert.Equal("SAVE20", result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_AppliesFixedDiscount_WhenValidCodeProvided()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidFixedDiscount();
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);
        var subtotal = 1000m;

        // Act
        var result = await service.ApplyDiscountAsync("FIXED50", subtotal);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(50m, result.DiscountAmount);
        Assert.Null(result.ErrorMessage);
        Assert.Equal("FIXED50", result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeIsNull()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync(null!, 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code is required", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeIsEmpty()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code is required", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeIsWhitespace()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("   ", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code is required", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeDoesNotExist()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.DiscountCodes.AddAsync(CreateValidPercentageDiscount());
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("INVALID", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Invalid discount code", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_IsCaseInsensitive_WhenMatchingCode()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.Code = "SAVE20"; // Uppercase in database
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("save20", 1000m); // Lowercase input

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeIsNotActive()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.IsActive = false;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code is no longer active", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeIsNotYetValid()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidFrom = DateTime.UtcNow.AddDays(1); // Starts tomorrow
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code is not yet valid", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenCodeHasExpired()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidUntil = DateTime.UtcNow.AddDays(-1); // Expired yesterday
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code has expired", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsError_WhenMaxUsesReached()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.MaxUses = 10;
        discount.TimesUsed = 10; // Already used 10 times
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal("Discount code has reached maximum uses", result.ErrorMessage);
        Assert.Null(result.CodeUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_IncrementsTimesUsed_WhenDiscountApplied()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.TimesUsed = 5;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        var updatedDiscount = await context.DiscountCodes.FindAsync(discount.Id);
        Assert.NotNull(updatedDiscount);
        Assert.Equal(6, updatedDiscount.TimesUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_DoesNotIncrementTimesUsed_WhenDiscountInvalid()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.IsActive = false;
        discount.TimesUsed = 5;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        var updatedDiscount = await context.DiscountCodes.FindAsync(discount.Id);
        Assert.NotNull(updatedDiscount);
        Assert.Equal(5, updatedDiscount.TimesUsed); // Should not increment
    }

    [Fact]
    public async Task ApplyDiscountAsync_CalculatesPercentageCorrectly_WithVariousSubtotals()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.DiscountPercent = 15;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result1 = await service.ApplyDiscountAsync("SAVE20", 100m);
        var result2 = await service.ApplyDiscountAsync("SAVE20", 500m);
        var result3 = await service.ApplyDiscountAsync("SAVE20", 1234.56m);

        // Assert
        Assert.Equal(15m, result1.DiscountAmount); // 15% of 100
        Assert.Equal(75m, result2.DiscountAmount); // 15% of 500
        Assert.Equal(185.184m, result3.DiscountAmount); // 15% of 1234.56
    }

    [Fact]
    public async Task ApplyDiscountAsync_CapsFixedDiscount_AtSubtotalAmount()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidFixedDiscount();
        discount.DiscountFixedAmount = 100m;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("FIXED50", 50m); // Subtotal less than discount

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(50m, result.DiscountAmount); // Capped at subtotal
    }

    [Fact]
    public async Task ApplyDiscountAsync_AppliesFullFixedDiscount_WhenSubtotalIsGreater()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidFixedDiscount();
        discount.DiscountFixedAmount = 100m;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("FIXED50", 500m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(100m, result.DiscountAmount); // Full discount applied
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithNoValidFrom_MeaningAlwaysValid()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidFrom = null; // No start date
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithNoValidUntil_MeaningNeverExpires()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidUntil = null; // No end date
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithNoMaxUses_MeaningUnlimitedUses()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.MaxUses = null; // Unlimited uses
        discount.TimesUsed = 1000; // Already used many times
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_AllowsLastUse_WhenTimesUsedEqualsMaxUsesMinusOne()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.MaxUses = 10;
        discount.TimesUsed = 9; // One use remaining
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);

        var updatedDiscount = await context.DiscountCodes.FindAsync(discount.Id);
        Assert.Equal(10, updatedDiscount!.TimesUsed); // Now at max
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesZeroSubtotal_ReturnsZeroDiscount()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 0m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount); // 20% of 0 = 0
    }

    [Fact]
    public async Task ApplyDiscountAsync_Handles100PercentDiscount_Correctly()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.DiscountPercent = 100;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(1000m, result.DiscountAmount); // 100% of 1000
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesDecimalPercentages_WithPrecision()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.DiscountPercent = 12.5m; // 12.5%
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 800m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(100m, result.DiscountAmount); // 12.5% of 800
    }

    [Fact]
    public async Task ApplyDiscountAsync_PreferencePercentage_WhenBothPercentAndFixedSet()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = new DiscountCode
        {
            Id = 10,
            Code = "BOTH",
            DiscountPercent = 20,
            DiscountFixedAmount = 50m,
            IsActive = true,
            TimesUsed = 0
        };
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("BOTH", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount); // Percentage takes precedence (20% of 1000)
    }

    [Fact]
    public async Task ApplyDiscountAsync_UsesFixedAmount_WhenPercentIsZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = new DiscountCode
        {
            Id = 11,
            Code = "FIXEDONLY",
            DiscountPercent = 0,
            DiscountFixedAmount = 75m,
            IsActive = true,
            TimesUsed = 0
        };
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("FIXEDONLY", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(75m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsZeroDiscount_WhenBothPercentAndFixedAreZero()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = new DiscountCode
        {
            Id = 12,
            Code = "ZERODISCOUNT",
            DiscountPercent = 0,
            DiscountFixedAmount = 0m,
            IsActive = true,
            TimesUsed = 0
        };
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("ZERODISCOUNT", 1000m);

        // Assert
        Assert.True(result.IsValid); // Still valid, just zero discount
        Assert.Equal(0m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsZeroDiscount_WhenFixedAmountIsNull()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = new DiscountCode
        {
            Id = 13,
            Code = "NULLFIXED",
            DiscountPercent = 0,
            DiscountFixedAmount = null,
            IsActive = true,
            TimesUsed = 0
        };
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("NULLFIXED", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(0m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesVeryLargeSubtotal_WithPercentageDiscount()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.DiscountPercent = 10;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 999999.99m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(99999.999m, result.DiscountAmount); // 10% of 999999.99
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesCancellation_WhenCancellationRequested()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await service.ApplyDiscountAsync("SAVE20", 1000m, cts.Token));
    }

    [Fact]
    public async Task ApplyDiscountAsync_ChecksValidFromWithPrecision_ToTheSecond()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidFrom = DateTime.UtcNow.AddSeconds(-1); // Started 1 second ago
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ChecksValidUntilWithPrecision_ToTheSecond()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.ValidUntil = DateTime.UtcNow.AddSeconds(1); // Expires in 1 second
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("SAVE20", 1000m);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(200m, result.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithMultipleConcurrentUsers_IncrementingCorrectly()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.MaxUses = 1000;
        discount.TimesUsed = 0;
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act - Simulate multiple sequential uses
        for (int i = 0; i < 5; i++)
        {
            await service.ApplyDiscountAsync("SAVE20", 1000m);
        }

        // Assert
        var updatedDiscount = await context.DiscountCodes.FindAsync(discount.Id);
        Assert.NotNull(updatedDiscount);
        Assert.Equal(5, updatedDiscount.TimesUsed);
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesMultipleDiscountCodes_InDatabase()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        await context.DiscountCodes.AddRangeAsync(
            CreateValidPercentageDiscount(),
            CreateValidFixedDiscount(),
            new DiscountCode
            {
                Id = 3,
                Code = "SPECIAL10",
                DiscountPercent = 10,
                IsActive = true,
                TimesUsed = 0
            }
        );
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result1 = await service.ApplyDiscountAsync("SAVE20", 1000m);
        var result2 = await service.ApplyDiscountAsync("FIXED50", 1000m);
        var result3 = await service.ApplyDiscountAsync("SPECIAL10", 1000m);

        // Assert
        Assert.True(result1.IsValid);
        Assert.Equal(200m, result1.DiscountAmount);

        Assert.True(result2.IsValid);
        Assert.Equal(50m, result2.DiscountAmount);

        Assert.True(result3.IsValid);
        Assert.Equal(100m, result3.DiscountAmount);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsUppercaseCode_InCodeUsedField()
    {
        // Arrange
        var context = CreateInMemoryDbContext();
        var discount = CreateValidPercentageDiscount();
        discount.Code = "SAVE20";
        await context.DiscountCodes.AddAsync(discount);
        await context.SaveChangesAsync();

        var service = new DiscountService(context);

        // Act
        var result = await service.ApplyDiscountAsync("save20", 1000m); // lowercase input

        // Assert
        Assert.Equal("SAVE20", result.CodeUsed); // Returns uppercase from database
    }
}
