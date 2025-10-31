using Webshop.Core.DTOs;
using Webshop.Core.Entities;
using Webshop.Core.Validation;

namespace Webshop.Core.UnitTests.Validation;

[Trait("Category", "Unit")]
public class DiscountCodeValidatorTests
{
    private readonly DiscountCodeValidator _validator;

    public DiscountCodeValidatorTests()
    {
        _validator = new DiscountCodeValidator();
    }

    #region Validate - General

    [Fact]
    public void Validate_WithNullDiscountCode_ReturnsInvalidResult()
    {
        // Act
        var result = _validator.Validate(null!);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code is required", result.Errors);
    }

    [Fact]
    public void Validate_WithValidPercentageDiscount_ReturnsValidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            DiscountFixedAmount = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_WithValidFixedDiscount_ReturnsValidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE50",
            DiscountPercent = 0m,
            DiscountFixedAmount = 50m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    #endregion

    #region ValidateCode

    [Fact]
    public void Validate_WithNullCodeValue_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = null!,
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code value is required", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyCodeValue_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code value is required", result.Errors);
    }

    [Fact]
    public void Validate_WithWhitespaceCodeValue_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "   ",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code value is required", result.Errors);
    }

    [Fact]
    public void Validate_WithTooShortCode_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "AB",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be at least 3 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongCode_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = new string('A', 51),
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code cannot exceed 50 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithLowercaseCode_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "save10",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be uppercase", result.Errors);
    }

    [Fact]
    public void Validate_WithMixedCaseCode_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "Save10",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be uppercase", result.Errors);
    }

    [Fact]
    public void Validate_WithNonAlphanumericCharacters_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE-10",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code can only contain letters and numbers", result.Errors);
    }

    [Fact]
    public void Validate_WithSpacesInCode_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE 10",
            DiscountPercent = 10m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code cannot contain spaces", result.Errors);
    }

    #endregion

    #region ValidateDiscountAmount

    [Fact]
    public void Validate_WithNoDiscountAmountSet_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 0m,
            DiscountFixedAmount = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must have either a percentage or fixed amount", result.Errors);
    }

    [Fact]
    public void Validate_WithBothPercentageAndFixed_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            DiscountFixedAmount = 50m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code cannot have both percentage and fixed amount", result.Errors);
    }

    [Fact]
    public void Validate_WithPercentageBelowMinimum_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 0.001m,
            DiscountFixedAmount = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount percentage must be at least 0,01%", result.Errors);
    }

    [Fact]
    public void Validate_WithPercentageAboveMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 101m,
            DiscountFixedAmount = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount percentage cannot exceed 100%", result.Errors);
    }

    [Fact]
    public void Validate_WithPercentageWithMoreThan2Decimals_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10.999m,
            DiscountFixedAmount = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount percentage can only have up to 2 decimal places", result.Errors);
    }

    [Fact]
    public void Validate_WithFixedAmountBelowMinimum_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 0m,
            DiscountFixedAmount = 0.001m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Fixed discount must be at least 0,01 kr", result.Errors);
    }

    [Fact]
    public void Validate_WithFixedAmountAboveMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 0m,
            DiscountFixedAmount = 10001m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Fixed discount cannot exceed"));
    }

    [Fact]
    public void Validate_WithFixedAmountWithMoreThan2Decimals_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 0m,
            DiscountFixedAmount = 50.999m,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Fixed discount can only have up to 2 decimal places", result.Errors);
    }

    #endregion

    #region ValidateDateRange

    [Fact]
    public void Validate_WithValidFromAfterValidUntil_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(10),
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Valid from date must be before valid until date", result.Errors);
    }

    [Fact]
    public void Validate_WithValidFromEqualToValidUntil_ReturnsInvalidResult()
    {
        // Arrange
        var date = DateTime.UtcNow;
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = date,
            ValidUntil = date
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Valid from date must be before valid until date", result.Errors);
    }

    [Fact]
    public void Validate_WithValidityPeriodExceeding365Days_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow,
            ValidUntil = DateTime.UtcNow.AddDays(366)
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code validity period cannot exceed 365 days", result.Errors);
    }

    [Fact]
    public void Validate_WithValidFromNotInUtc_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.Now,
            ValidUntil = null
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Valid from date must be in UTC", result.Errors);
    }

    [Fact]
    public void Validate_WithValidUntilNotInUtc_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = null,
            ValidUntil = DateTime.Now
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Valid until date must be in UTC", result.Errors);
    }

    [Fact]
    public void Validate_WithValidDateRange_ReturnsValidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow,
            ValidUntil = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateUsageLimits

    [Fact]
    public void Validate_WithNegativeTimesUsed_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            TimesUsed = -1
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Times used cannot be negative", result.Errors);
    }

    [Fact]
    public void Validate_WithMaxUsesZero_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 0
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Max uses must be greater than zero", result.Errors);
    }

    [Fact]
    public void Validate_WithNegativeMaxUses_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = -10
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Max uses must be greater than zero", result.Errors);
    }

    [Fact]
    public void Validate_WithMaxUsesExceedingLimit_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100001
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Max uses cannot exceed 100000", result.Errors);
    }

    [Fact]
    public void Validate_WithTimesUsedExceedingMaxUses_ReturnsInvalidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 101
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Times used cannot exceed max uses", result.Errors);
    }

    [Fact]
    public void Validate_WithTimesUsedEqualToMaxUses_ReturnsValidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 100
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithNullMaxUses_ReturnsValidResult()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = null,
            TimesUsed = 500
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region IsActive

    [Fact]
    public void IsActive_WithNullCode_ReturnsFalse()
    {
        // Act
        var result = _validator.IsActive(null!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsActive_WithIsActiveFalse_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = false
        };

        // Act
        var result = _validator.IsActive(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsActive_WithValidFromInFuture_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var result = _validator.IsActive(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsActive_WithValidUntilInPast_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidUntil = DateTime.UtcNow.AddDays(-5)
        };

        // Act
        var result = _validator.IsActive(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsActive_WithValidPeriod_ReturnsTrue()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-5),
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var result = _validator.IsActive(code);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsActive_WithNoDateRestrictions_ReturnsTrue()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = null,
            ValidUntil = null
        };

        // Act
        var result = _validator.IsActive(code);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region IsWithinUsageLimit

    [Fact]
    public void IsWithinUsageLimit_WithNullCode_ReturnsFalse()
    {
        // Act
        var result = _validator.IsWithinUsageLimit(null!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWithinUsageLimit_WithNullMaxUses_ReturnsTrue()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = null,
            TimesUsed = 1000
        };

        // Act
        var result = _validator.IsWithinUsageLimit(code);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinUsageLimit_WithUsagesUnderLimit_ReturnsTrue()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 50
        };

        // Act
        var result = _validator.IsWithinUsageLimit(code);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinUsageLimit_WithUsagesAtLimit_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 100
        };

        // Act
        var result = _validator.IsWithinUsageLimit(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWithinUsageLimit_WithUsagesExceedingLimit_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 101
        };

        // Act
        var result = _validator.IsWithinUsageLimit(code);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region CanBeUsed

    [Fact]
    public void CanBeUsed_WithInactiveCode_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = false,
            MaxUses = 100,
            TimesUsed = 50
        };

        // Act
        var result = _validator.CanBeUsed(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanBeUsed_WithUsageLimitReached_ReturnsFalse()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            MaxUses = 100,
            TimesUsed = 100
        };

        // Act
        var result = _validator.CanBeUsed(code);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CanBeUsed_WithValidCodeUnderUsageLimit_ReturnsTrue()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "SAVE10",
            DiscountPercent = 10m,
            IsActive = true,
            ValidFrom = DateTime.UtcNow.AddDays(-5),
            ValidUntil = DateTime.UtcNow.AddDays(5),
            MaxUses = 100,
            TimesUsed = 50
        };

        // Act
        var result = _validator.CanBeUsed(code);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Multiple Errors

    [Fact]
    public void Validate_WithMultipleErrors_ReturnsAllErrors()
    {
        // Arrange
        var code = new DiscountCode
        {
            Code = "ab",
            DiscountPercent = 0m,
            DiscountFixedAmount = null,
            IsActive = true,
            TimesUsed = -5,
            MaxUses = -10
        };

        // Act
        var result = _validator.Validate(code);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be at least 3 characters", result.Errors);
        Assert.Contains("Discount code must be uppercase", result.Errors);
        Assert.Contains("Discount code must have either a percentage or fixed amount", result.Errors);
        Assert.Contains("Times used cannot be negative", result.Errors);
        Assert.Contains("Max uses must be greater than zero", result.Errors);
        Assert.True(result.Errors.Count >= 5);
    }

    #endregion
}
