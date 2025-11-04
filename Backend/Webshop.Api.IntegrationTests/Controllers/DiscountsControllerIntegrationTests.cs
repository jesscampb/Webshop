using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Webshop.Core.Entities;
using Webshop.Infrastructure;

namespace Webshop.Api.IntegrationTests.Controllers;

// Response DTOs for discount validation
public record DiscountValidationResponse(bool Valid, decimal DiscountAmount, string Code);
public record ErrorResponse(string Error);

[Trait("Category", "API")]
public class DiscountsControllerIntegrationTests : IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public DiscountsControllerIntegrationTests()
    {
        _factory = new CustomWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        // Clean database before each test
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        db.DiscountCodes.RemoveRange(db.DiscountCodes);
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private async Task SeedDiscountCodeAsync(DiscountCode discountCode)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        db.DiscountCodes.Add(discountCode);
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task ValidateCode_ReturnsOk_WhenValidPercentageDiscountCode()
    {
        // Arrange - Seed a valid percentage discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "SAVE20",
            DiscountPercent = 20m,
            IsActive = true,
            TimesUsed = 0
        });

        // Act - Call POST /api/discounts/validate with valid code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=SAVE20&subtotal=1000", 
            null);

        // Assert - Verify successful validation with correct discount amount
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.Valid.Should().BeTrue();
        result.DiscountAmount.Should().Be(200m); // 20% of 1000
        result.Code.Should().Be("SAVE20");
    }

    [Fact]
    public async Task ValidateCode_ReturnsOk_WhenValidFixedAmountDiscountCode()
    {
        // Arrange - Seed a fixed amount discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "FIXED50",
            DiscountPercent = 0,
            DiscountFixedAmount = 50m,
            IsActive = true,
            TimesUsed = 0
        });

        // Act - Call POST /api/discounts/validate
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=FIXED50&subtotal=500", 
            null);

        // Assert - Verify fixed discount amount
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.DiscountAmount.Should().Be(50m);
    }

    [Fact]
    public async Task ValidateCode_CapsFixedDiscount_WhenDiscountExceedsSubtotal()
    {
        // Arrange - Seed a fixed discount larger than subtotal
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "BIGDISCOUNT",
            DiscountPercent = 0,
            DiscountFixedAmount = 100m,
            IsActive = true,
            TimesUsed = 0
        });

        // Act - Apply to small subtotal
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=BIGDISCOUNT&subtotal=50", 
            null);

        // Assert - Discount should be capped at subtotal
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.DiscountAmount.Should().Be(50m); // Capped at subtotal, not 100
    }

    [Fact]
    public async Task ValidateCode_IsCaseInsensitive_WhenValidatingCode()
    {
        // Arrange - Seed discount code in uppercase
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "SUMMER2024",
            DiscountPercent = 15m,
            IsActive = true,
            TimesUsed = 0
        });

        // Act - Use lowercase code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=summer2024&subtotal=200", 
            null);

        // Assert - Should work regardless of case
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.Valid.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsEmpty()
    {
        // Act - Call with empty code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=&subtotal=100", 
            null);

        // Assert - Should return 400 Bad Request
        // Note: ASP.NET model binding returns ValidationProblemDetails for empty strings
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsMissing()
    {
        // Act - Call without code parameter
        var response = await _client.PostAsync(
            "/api/discounts/validate?subtotal=100", 
            null);

        // Assert - Should return 400 Bad Request
        // Note: ASP.NET model binding returns ValidationProblemDetails for missing required parameters
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeDoesNotExist()
    {
        // Act - Call with non-existent code (no discount codes seeded)
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=INVALID&subtotal=100", 
            null);

        // Assert - Should return 400 Bad Request with invalid code message
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.Error.Should().Be("Invalid discount code");
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsInactive()
    {
        // Arrange - Seed an inactive discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "INACTIVE",
            DiscountPercent = 10m,
            IsActive = false,
            TimesUsed = 0
        });

        // Act - Try to use inactive code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=INACTIVE&subtotal=100", 
            null);

        // Assert - Should reject inactive code
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.Error.Should().Be("Discount code is no longer active");
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeNotYetValid()
    {
        // Arrange - Seed a future discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "FUTURE",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(7), // Valid 7 days from now
            TimesUsed = 0
        });

        // Act - Try to use future code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=FUTURE&subtotal=100", 
            null);

        // Assert - Should reject not-yet-valid code
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.Error.Should().Be("Discount code is not yet valid");
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeHasExpired()
    {
        // Arrange - Seed an expired discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "EXPIRED",
            DiscountPercent = 10m,
            IsActive = true,
            ValidUntil = DateTime.UtcNow.AddDays(-1), // Expired yesterday
            TimesUsed = 0
        });

        // Act - Try to use expired code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=EXPIRED&subtotal=100", 
            null);

        // Assert - Should reject expired code
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.Error.Should().Be("Discount code has expired");
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenMaxUsesReached()
    {
        // Arrange - Seed a discount code that's already at max uses
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "LIMITED",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 5,
            TimesUsed = 5 // Already used 5 times
        });

        // Act - Try to use exhausted code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=LIMITED&subtotal=100", 
            null);

        // Assert - Should reject code at max uses
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.Error.Should().Be("Discount code has reached maximum uses");
    }

    [Fact]
    public async Task ValidateCode_IncrementsUsageCount_WhenCodeIsValidated()
    {
        // Arrange - Seed a discount code with usage tracking
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "TRACKED",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 10,
            TimesUsed = 3 // Already used 3 times
        });

        // Act - Validate the code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=TRACKED&subtotal=100", 
            null);

        // Assert - Verify usage count was incremented in database
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var discountCode = await db.DiscountCodes.FindAsync(1);
        
        discountCode.Should().NotBeNull();
        discountCode!.TimesUsed.Should().Be(4); // Incremented from 3 to 4
    }

    [Fact]
    public async Task ValidateCode_AcceptsCodeWithinValidDateRange()
    {
        // Arrange - Seed a code with valid date range
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "TIMEBOUND",
            DiscountPercent = 15m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-7), // Valid since 7 days ago
            ValidUntil = DateTime.UtcNow.AddDays(7), // Valid until 7 days from now
            TimesUsed = 0
        });

        // Act - Use code within valid period
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=TIMEBOUND&subtotal=200", 
            null);

        // Assert - Should accept code within date range
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.Valid.Should().BeTrue();
        result.DiscountAmount.Should().Be(30m); // 15% of 200
    }

    [Fact]
    public async Task ValidateCode_AcceptsCodeWithNoDateRestrictions()
    {
        // Arrange - Seed a code with no date restrictions
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "ANYTIME",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = null, // No start date
            ValidUntil = null, // No end date
            TimesUsed = 0
        });

        // Act - Use code
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=ANYTIME&subtotal=100", 
            null);

        // Assert - Should work without date restrictions
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.Valid.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateCode_AcceptsCodeWithNoUsageLimit()
    {
        // Arrange - Seed a code with no usage limit
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "UNLIMITED",
            DiscountPercent = 5m,
            IsActive = true,
            MaxUses = null, // No usage limit
            TimesUsed = 100 // Already used 100 times but no limit
        });

        // Act - Use code even with high usage count
        var response = await _client.PostAsync(
            "/api/discounts/validate?code=UNLIMITED&subtotal=200", 
            null);

        // Assert - Should work without usage limit
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await response.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result.Should().NotBeNull();
        result!.Valid.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateCode_CalculatesCorrectPercentageDiscount_ForVariousSubtotals()
    {
        // Arrange - Seed a percentage discount code
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "PERCENT25",
            DiscountPercent = 25m,
            IsActive = true,
            TimesUsed = 0
        });

        // Act & Assert - Test with subtotal 800
        var response1 = await _client.PostAsync(
            "/api/discounts/validate?code=PERCENT25&subtotal=800", 
            null);
        response1.StatusCode.Should().Be(HttpStatusCode.OK);
        var result1 = await response1.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result1.Should().NotBeNull();
        result1!.DiscountAmount.Should().Be(200m); // 25% of 800

        // Reinitialize to reset usage count
        await InitializeAsync();
        await SeedDiscountCodeAsync(new DiscountCode
        {
            Id = 1,
            Code = "PERCENT25",
            DiscountPercent = 25m,
            IsActive = true,
            TimesUsed = 0
        });

        // Test with subtotal 1234.56
        var response2 = await _client.PostAsync(
            "/api/discounts/validate?code=PERCENT25&subtotal=1234.56", 
            null);
        response2.StatusCode.Should().Be(HttpStatusCode.OK);
        var result2 = await response2.Content.ReadFromJsonAsync<DiscountValidationResponse>();
        result2.Should().NotBeNull();
        result2!.DiscountAmount.Should().Be(308.64m); // 25% of 1234.56
    }
}
