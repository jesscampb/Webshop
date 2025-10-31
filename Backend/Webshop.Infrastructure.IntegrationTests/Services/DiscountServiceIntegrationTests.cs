using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Webshop.Core.Entities;
using Webshop.Infrastructure;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.IntegrationTests.Services;

[Trait("Category", "Integration")]
public class DiscountServiceIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly DiscountService _discountService;

    public DiscountServiceIntegrationTests()
    {
        // Arrange - Setup test database with unique name for each test instance
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);
        _discountService = new DiscountService(_dbContext);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeIsNull()
    {
        // Arrange - No discount code provided
        string? code = null;
        decimal subtotal = 100m;

        // Act - Apply discount with null code
        var result = await _discountService.ApplyDiscountAsync(code!, subtotal);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code is required");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeIsEmpty()
    {
        // Arrange - Empty discount code provided
        string code = "";
        decimal subtotal = 100m;

        // Act - Apply discount with empty code
        var result = await _discountService.ApplyDiscountAsync(code, subtotal);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code is required");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeIsWhitespace()
    {
        // Arrange - Whitespace discount code provided
        string code = "   ";
        decimal subtotal = 100m;

        // Act - Apply discount with whitespace code
        var result = await _discountService.ApplyDiscountAsync(code, subtotal);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code is required");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeDoesNotExist()
    {
        // Arrange - Add a different discount code to database
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "EXISTING",
            DiscountPercent = 10m,
            IsActive = true
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with non-existing code
        var result = await _discountService.ApplyDiscountAsync("NONEXISTENT", 100m);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Invalid discount code");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeIsNotActive()
    {
        // Arrange - Add inactive discount code to database
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "INACTIVE",
            DiscountPercent = 10m,
            IsActive = false
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with inactive code
        var result = await _discountService.ApplyDiscountAsync("INACTIVE", 100m);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code is no longer active");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeIsNotYetValid()
    {
        // Arrange - Add discount code that is valid in the future
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "FUTURE",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(1)
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with future code
        var result = await _discountService.ApplyDiscountAsync("FUTURE", 100m);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code is not yet valid");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeHasExpired()
    {
        // Arrange - Add expired discount code to database
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "EXPIRED",
            DiscountPercent = 10m,
            IsActive = true,
            ValidUntil = DateTime.UtcNow.AddDays(-1)
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with expired code
        var result = await _discountService.ApplyDiscountAsync("EXPIRED", 100m);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code has expired");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsInvalidResult_WhenCodeReachedMaxUses()
    {
        // Arrange - Add discount code that has reached max uses
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "MAXED",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 5,
            TimesUsed = 5
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with maxed out code
        var result = await _discountService.ApplyDiscountAsync("MAXED", 100m);

        // Assert - Verify invalid result with appropriate error message
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.DiscountAmount.Should().Be(0);
        result.ErrorMessage.Should().Be("Discount code has reached maximum uses");
        result.CodeUsed.Should().BeNull();
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsValidResultWithPercentDiscount_WhenCodeIsValid()
    {
        // Arrange - Add valid percentage discount code
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "SAVE20",
            DiscountPercent = 20m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply valid discount code
        var result = await _discountService.ApplyDiscountAsync("SAVE20", 100m);

        // Assert - Verify valid result with correct discount amount
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(20m); // 20% of 100
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("SAVE20");
    }

    [Fact]
    public async Task ApplyDiscountAsync_IncrementsTimesUsed_WhenDiscountIsApplied()
    {
        // Arrange - Add valid discount code with initial usage count
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "INCREMENT",
            DiscountPercent = 10m,
            IsActive = true,
            TimesUsed = 3
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount code
        await _discountService.ApplyDiscountAsync("INCREMENT", 100m);

        // Assert - Verify times used is incremented in database
        var updatedCode = await _dbContext.DiscountCodes.FirstAsync(dc => dc.Code == "INCREMENT");
        updatedCode.TimesUsed.Should().Be(4);
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsValidResultWithFixedDiscount_WhenFixedAmountIsLessThanSubtotal()
    {
        // Arrange - Add valid fixed amount discount code
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "FIXED10",
            DiscountPercent = 0,
            DiscountFixedAmount = 10m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply fixed discount code
        var result = await _discountService.ApplyDiscountAsync("FIXED10", 100m);

        // Assert - Verify valid result with fixed discount amount
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(10m);
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("FIXED10");
    }

    [Fact]
    public async Task ApplyDiscountAsync_ReturnsDiscountEqualToSubtotal_WhenFixedAmountIsGreaterThanSubtotal()
    {
        // Arrange - Add discount code with fixed amount greater than subtotal
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "BIGSAVE",
            DiscountPercent = 0,
            DiscountFixedAmount = 150m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount code
        var result = await _discountService.ApplyDiscountAsync("BIGSAVE", 100m);

        // Assert - Verify discount is capped at subtotal
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(100m); // Capped at subtotal
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("BIGSAVE");
    }

    [Fact]
    public async Task ApplyDiscountAsync_HandlesCaseInsensitiveCode_WhenCodeIsLowercase()
    {
        // Arrange - Add discount code in uppercase
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount code in lowercase
        var result = await _discountService.ApplyDiscountAsync("save10", 100m);

        // Assert - Verify discount is applied successfully
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(10m);
        result.CodeUsed.Should().Be("SAVE10");
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithValidDateRange_WhenCurrentDateIsWithinRange()
    {
        // Arrange - Add discount code with valid date range
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "TIMERANGE",
            DiscountPercent = 15m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(1),
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount code within valid range
        var result = await _discountService.ApplyDiscountAsync("TIMERANGE", 100m);

        // Assert - Verify discount is applied successfully
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(15m);
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("TIMERANGE");
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksWithMaxUsesNotReached_WhenUsageIsBelowMax()
    {
        // Arrange - Add discount code with max uses not yet reached
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "LIMITED",
            DiscountPercent = 25m,
            IsActive = true,
            MaxUses = 10,
            TimesUsed = 5,
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount code
        var result = await _discountService.ApplyDiscountAsync("LIMITED", 100m);

        // Assert - Verify discount is applied successfully
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(25m);
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("LIMITED");

        // Verify times used is incremented
        var updatedCode = await _dbContext.DiscountCodes.FirstAsync(dc => dc.Code == "LIMITED");
        updatedCode.TimesUsed.Should().Be(6);
    }

    [Fact]
    public async Task ApplyDiscountAsync_CalculatesCorrectPercentDiscount_WithDecimalSubtotal()
    {
        // Arrange - Add percentage discount code
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "DECIMAL",
            DiscountPercent = 15m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount with decimal subtotal
        var result = await _discountService.ApplyDiscountAsync("DECIMAL", 123.45m);

        // Assert - Verify correct discount calculation
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(18.5175m); // 15% of 123.45
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("DECIMAL");
    }

    [Fact]
    public async Task ApplyDiscountAsync_Returns100PercentDiscount_When100PercentCodeIsUsed()
    {
        // Arrange - Add 100% discount code
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "FREESHIP",
            DiscountPercent = 100m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply 100% discount code
        var result = await _discountService.ApplyDiscountAsync("FREESHIP", 50m);

        // Assert - Verify full discount is applied
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.DiscountAmount.Should().Be(50m); // 100% of 50
        result.ErrorMessage.Should().BeNull();
        result.CodeUsed.Should().Be("FREESHIP");
    }

    [Fact]
    public async Task ApplyDiscountAsync_WorksCorrectlyWithCancellationToken_WhenCancelled()
    {
        // Arrange - Setup cancellation token that is already cancelled
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert - Verify that cancellation is handled
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await _discountService.ApplyDiscountAsync("ANYCODE", 100m, cts.Token));
    }

    [Fact]
    public async Task ApplyDiscountAsync_DoesNotIncrementTimesUsed_WhenDiscountIsInvalid()
    {
        // Arrange - Add inactive discount code
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "INACTIVE",
            DiscountPercent = 10m,
            IsActive = false,
            TimesUsed = 5
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply invalid discount code
        await _discountService.ApplyDiscountAsync("INACTIVE", 100m);

        // Assert - Verify times used is not incremented
        var unchangedCode = await _dbContext.DiscountCodes.FirstAsync(dc => dc.Code == "INACTIVE");
        unchangedCode.TimesUsed.Should().Be(5);
    }

    [Fact]
    public async Task ApplyDiscountAsync_PersistsIncrementToDatabase_WhenMultipleDiscountsApplied()
    {
        // Arrange - Add discount code with initial usage
        var discountCode = new DiscountCode
        {
            Id = 1,
            Code = "MULTI",
            DiscountPercent = 5m,
            IsActive = true,
            TimesUsed = 0
        };

        await _dbContext.DiscountCodes.AddAsync(discountCode);
        await _dbContext.SaveChangesAsync();

        // Act - Apply discount multiple times
        await _discountService.ApplyDiscountAsync("MULTI", 100m);
        await _discountService.ApplyDiscountAsync("MULTI", 100m);
        await _discountService.ApplyDiscountAsync("MULTI", 100m);

        // Assert - Verify times used is correctly incremented
        var updatedCode = await _dbContext.DiscountCodes.FirstAsync(dc => dc.Code == "MULTI");
        updatedCode.TimesUsed.Should().Be(3);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
