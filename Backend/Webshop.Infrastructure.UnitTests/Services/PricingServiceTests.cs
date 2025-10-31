using Webshop.Core.Entities;
using Webshop.Infrastructure.Services;

namespace Webshop.Infrastructure.UnitTests.Services;

[Trait("Category", "Unit")]
public class PricingServiceTests
{
    private readonly PricingService _service;

    public PricingServiceTests()
    {
        _service = new PricingService();
    }

    #region CalculateSubtotal Tests

    [Fact]
    public void CalculateSubtotal_ReturnsZero_WhenItemsIsNull()
    {
        // Act
        var result = _service.CalculateSubtotal(null!);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateSubtotal_ReturnsZero_WhenItemsIsEmpty()
    {
        // Arrange
        var items = new List<OrderItem>();

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateSubtotal_CalculatesCorrectly_WithSingleItem()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(200m, result);
    }

    [Fact]
    public void CalculateSubtotal_CalculatesCorrectly_WithMultipleItems()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 },
            new OrderItem { UnitPrice = 50m, Quantity = 3 },
            new OrderItem { UnitPrice = 25m, Quantity = 4 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(450m, result); // (100*2) + (50*3) + (25*4) = 200 + 150 + 100
    }

    [Fact]
    public void CalculateSubtotal_SkipsNullItems_InCollection()
    {
        // Arrange
        var items = new List<OrderItem?>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 },
            null,
            new OrderItem { UnitPrice = 50m, Quantity = 1 }
        };

        // Act
        var result = _service.CalculateSubtotal(items!);

        // Assert
        Assert.Equal(250m, result); // 200 + 50
    }

    [Fact]
    public void CalculateSubtotal_SkipsItems_WithNegativeQuantity()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 },
            new OrderItem { UnitPrice = 50m, Quantity = -1 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(200m, result); // Only counts first item
    }

    [Fact]
    public void CalculateSubtotal_SkipsItems_WithZeroQuantity()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 },
            new OrderItem { UnitPrice = 50m, Quantity = 0 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(200m, result);
    }

    [Fact]
    public void CalculateSubtotal_SkipsItems_WithNegativePrice()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 100m, Quantity = 2 },
            new OrderItem { UnitPrice = -50m, Quantity = 1 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(200m, result);
    }

    [Fact]
    public void CalculateSubtotal_RoundsToTwoDecimals_WithPreciseCalculation()
    {
        // Arrange
        var items = new List<OrderItem>
        {
            new OrderItem { UnitPrice = 33.333m, Quantity = 3 }
        };

        // Act
        var result = _service.CalculateSubtotal(items);

        // Assert
        Assert.Equal(100.00m, result); // 33.333 * 3 = 99.999, rounded away from zero to 100.00
    }

    #endregion

    #region CalculateTax Tests

    [Fact]
    public void CalculateTax_CalculatesCorrectly_WithValidInputs()
    {
        // Act
        var result = _service.CalculateTax(1000m, 0.25m); // 25% tax

        // Assert
        Assert.Equal(250m, result);
    }

    [Fact]
    public void CalculateTax_ReturnsZero_WhenAmountIsNegative()
    {
        // Act
        var result = _service.CalculateTax(-100m, 0.25m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTax_ReturnsZero_WhenAmountIsZero()
    {
        // Act
        var result = _service.CalculateTax(0m, 0.25m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTax_ThrowsException_WhenTaxRateIsNegative()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.CalculateTax(1000m, -0.1m));
    }

    [Fact]
    public void CalculateTax_ThrowsException_WhenTaxRateIsGreaterThanOne()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.CalculateTax(1000m, 1.5m));
    }

    [Fact]
    public void CalculateTax_HandlesZeroTaxRate_Correctly()
    {
        // Act
        var result = _service.CalculateTax(1000m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTax_HandlesMaxTaxRate_Correctly()
    {
        // Act
        var result = _service.CalculateTax(1000m, 1m); // 100% tax

        // Assert
        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateTax_RoundsToTwoDecimals_WithPreciseCalculation()
    {
        // Act
        var result = _service.CalculateTax(100.55m, 0.125m); // 12.5% tax

        // Assert
        Assert.Equal(12.57m, result); // 100.55 * 0.125 = 12.56875, rounded to 12.57
    }

    #endregion

    #region ApplyPercentageDiscount Tests

    [Fact]
    public void ApplyPercentageDiscount_CalculatesCorrectly_WithValidInputs()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, 20m);

        // Assert
        Assert.Equal(200m, result); // 20% of 1000
    }

    [Fact]
    public void ApplyPercentageDiscount_ReturnsZero_WhenAmountIsNegative()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(-100m, 20m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ApplyPercentageDiscount_ReturnsZero_WhenPercentageIsNegative()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, -10m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ApplyPercentageDiscount_CapsAt100Percent_WhenPercentageExceeds100()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, 150m);

        // Assert
        Assert.Equal(1000m, result); // Capped at 100%
    }

    [Fact]
    public void ApplyPercentageDiscount_RespectsMaxDiscount_WhenProvided()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, 50m, maxDiscount: 100m);

        // Assert
        Assert.Equal(100m, result); // Would be 500, but capped at maxDiscount
    }

    [Fact]
    public void ApplyPercentageDiscount_DoesNotCapDiscount_WhenBelowMaxDiscount()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, 5m, maxDiscount: 100m);

        // Assert
        Assert.Equal(50m, result); // 5% = 50, which is below max
    }

    [Fact]
    public void ApplyPercentageDiscount_EnsuresDiscountDoesNotExceedAmount()
    {
        // Act - This shouldn't happen in practice but ensures safety
        var result = _service.ApplyPercentageDiscount(100m, 100m);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void ApplyPercentageDiscount_HandlesDecimalPercentages_Correctly()
    {
        // Act
        var result = _service.ApplyPercentageDiscount(1000m, 12.5m);

        // Assert
        Assert.Equal(125m, result); // 12.5% of 1000
    }

    #endregion

    #region ApplyFixedDiscount Tests

    [Fact]
    public void ApplyFixedDiscount_ReturnsFullDiscount_WhenLessThanAmount()
    {
        // Act
        var result = _service.ApplyFixedDiscount(1000m, 100m);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void ApplyFixedDiscount_CapsAtAmount_WhenDiscountExceedsAmount()
    {
        // Act
        var result = _service.ApplyFixedDiscount(50m, 100m);

        // Assert
        Assert.Equal(50m, result); // Capped at amount
    }

    [Fact]
    public void ApplyFixedDiscount_ReturnsZero_WhenAmountIsNegative()
    {
        // Act
        var result = _service.ApplyFixedDiscount(-100m, 50m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ApplyFixedDiscount_ReturnsZero_WhenDiscountIsNegative()
    {
        // Act
        var result = _service.ApplyFixedDiscount(1000m, -50m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ApplyFixedDiscount_HandlesZeroAmount_Correctly()
    {
        // Act
        var result = _service.ApplyFixedDiscount(0m, 100m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ApplyFixedDiscount_HandlesZeroDiscount_Correctly()
    {
        // Act
        var result = _service.ApplyFixedDiscount(1000m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    #endregion

    #region CalculateShipping Tests

    [Fact]
    public void CalculateShipping_ReturnsFreeShipping_WhenSwedenSubtotalAboveThreshold()
    {
        // Act
        var result = _service.CalculateShipping(500m, "SE");

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateShipping_ReturnsStandardShipping_WhenSwedenSubtotalBelowThreshold()
    {
        // Act
        var result = _service.CalculateShipping(400m, "SE");

        // Assert
        Assert.Equal(49m, result);
    }

    [Fact]
    public void CalculateShipping_ReturnsExpressShipping_WhenSwedenAndExpress()
    {
        // Act
        var result = _service.CalculateShipping(100m, "SE", expressShipping: true);

        // Assert
        Assert.Equal(99m, result);
    }

    [Fact]
    public void CalculateShipping_ReturnsInternationalShipping_WhenNotSweden()
    {
        // Act
        var result = _service.CalculateShipping(100m, "US");

        // Assert
        Assert.Equal(149m, result);
    }

    [Fact]
    public void CalculateShipping_ReturnsInternationalExpress_WhenNotSwedenAndExpress()
    {
        // Act
        var result = _service.CalculateShipping(100m, "US", expressShipping: true);

        // Assert
        Assert.Equal(248m, result); // 99 + 149
    }

    [Fact]
    public void CalculateShipping_IsCaseInsensitive_ForCountryCode()
    {
        // Act
        var result1 = _service.CalculateShipping(100m, "se");
        var result2 = _service.CalculateShipping(100m, "Se");
        var result3 = _service.CalculateShipping(100m, "SE");

        // Assert
        Assert.Equal(49m, result1);
        Assert.Equal(49m, result2);
        Assert.Equal(49m, result3);
    }

    [Fact]
    public void CalculateShipping_DefaultsToSweden_WhenCountryIsNull()
    {
        // Act
        var result = _service.CalculateShipping(100m, null!);

        // Assert
        Assert.Equal(49m, result); // Sweden standard shipping
    }

    [Fact]
    public void CalculateShipping_DefaultsToSweden_WhenCountryIsEmpty()
    {
        // Act
        var result = _service.CalculateShipping(100m, "");

        // Assert
        Assert.Equal(49m, result);
    }

    [Fact]
    public void CalculateShipping_DefaultsToSweden_WhenCountryIsWhitespace()
    {
        // Act
        var result = _service.CalculateShipping(100m, "   ");

        // Assert
        Assert.Equal(49m, result);
    }

    [Fact]
    public void CalculateShipping_ReturnsZero_WhenSubtotalIsNegative()
    {
        // Act
        var result = _service.CalculateShipping(-100m, "SE");

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateShipping_NoFreeShipping_WhenInternationalAboveThreshold()
    {
        // Act
        var result = _service.CalculateShipping(1000m, "US");

        // Assert
        Assert.Equal(149m, result); // Still charges international shipping
    }

    #endregion

    #region RoundCurrency Tests

    [Fact]
    public void RoundCurrency_RoundsToTwoDecimals_AwayFromZero()
    {
        // Act
        var result1 = _service.RoundCurrency(10.125m);
        var result2 = _service.RoundCurrency(10.124m);

        // Assert
        Assert.Equal(10.13m, result1); // Rounds up
        Assert.Equal(10.12m, result2); // Rounds down
    }

    [Fact]
    public void RoundCurrency_HandlesNegativeNumbers_Correctly()
    {
        // Act
        var result = _service.RoundCurrency(-10.125m);

        // Assert
        Assert.Equal(-10.13m, result);
    }

    [Fact]
    public void RoundCurrency_HandlesZero_Correctly()
    {
        // Act
        var result = _service.RoundCurrency(0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void RoundCurrency_HandlesWholNumbers_Correctly()
    {
        // Act
        var result = _service.RoundCurrency(100m);

        // Assert
        Assert.Equal(100m, result);
    }

    #endregion

    #region IsValidPrice Tests

    [Fact]
    public void IsValidPrice_ReturnsTrue_ForValidPrice()
    {
        // Act
        var result = _service.IsValidPrice(99.99m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsFalse_WhenPriceIsNegative()
    {
        // Act
        var result = _service.IsValidPrice(-10m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsFalse_WhenPriceExceedsMaximum()
    {
        // Act
        var result = _service.IsValidPrice(1000001m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsTrue_WhenPriceIsZero()
    {
        // Act
        var result = _service.IsValidPrice(0m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsTrue_WhenPriceIsMaximum()
    {
        // Act
        var result = _service.IsValidPrice(1000000m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsFalse_WhenPriceHasMoreThanTwoDecimals()
    {
        // Act
        var result = _service.IsValidPrice(99.999m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsTrue_WhenPriceHasOneDecimal()
    {
        // Act
        var result = _service.IsValidPrice(99.9m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidPrice_ReturnsTrue_WhenPriceHasTwoDecimals()
    {
        // Act
        var result = _service.IsValidPrice(99.99m);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region CalculateOrderTotal Tests

    [Fact]
    public void CalculateOrderTotal_CalculatesCorrectly_WithAllPositiveValues()
    {
        // Act
        var result = _service.CalculateOrderTotal(1000m, 100m, 225m, 49m);

        // Assert
        Assert.Equal(1174m, result); // 1000 - 100 + 225 + 49
    }

    [Fact]
    public void CalculateOrderTotal_TreatsNegativeSubtotal_AsZero()
    {
        // Act
        var result = _service.CalculateOrderTotal(-1000m, 0m, 0m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateOrderTotal_TreatsNegativeDiscount_AsZero()
    {
        // Act
        var result = _service.CalculateOrderTotal(1000m, -100m, 0m, 0m);

        // Assert
        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateOrderTotal_TreatsNegativeTax_AsZero()
    {
        // Act
        var result = _service.CalculateOrderTotal(1000m, 0m, -100m, 0m);

        // Assert
        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateOrderTotal_TreatsNegativeShipping_AsZero()
    {
        // Act
        var result = _service.CalculateOrderTotal(1000m, 0m, 0m, -50m);

        // Assert
        Assert.Equal(1000m, result);
    }

    [Fact]
    public void CalculateOrderTotal_CapsDiscount_AtSubtotalAmount()
    {
        // Act
        var result = _service.CalculateOrderTotal(100m, 200m, 0m, 0m);

        // Assert
        Assert.Equal(0m, result); // Discount capped at subtotal
    }

    [Fact]
    public void CalculateOrderTotal_EnsuresTotalNotNegative_WhenDiscountExceedsSubtotal()
    {
        // Act
        var result = _service.CalculateOrderTotal(100m, 500m, 0m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateOrderTotal_HandlesZeroValues_Correctly()
    {
        // Act
        var result = _service.CalculateOrderTotal(0m, 0m, 0m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateOrderTotal_RoundsToTwoDecimals_WithPreciseCalculation()
    {
        // Act
        var result = _service.CalculateOrderTotal(100.555m, 10.555m, 22.555m, 5.555m);

        // Assert
        Assert.Equal(118.11m, result); // Properly rounded
    }

    #endregion

    #region QualifiesForFreeShipping Tests

    [Fact]
    public void QualifiesForFreeShipping_ReturnsTrue_WhenSwedenAndAboveThreshold()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(500m, "SE");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void QualifiesForFreeShipping_ReturnsFalse_WhenSwedenAndBelowThreshold()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(499m, "SE");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void QualifiesForFreeShipping_ReturnsFalse_WhenNotSweden()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(1000m, "US");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void QualifiesForFreeShipping_ReturnsFalse_WhenCountryIsNull()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(1000m, null!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void QualifiesForFreeShipping_ReturnsFalse_WhenCountryIsEmpty()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(1000m, "");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void QualifiesForFreeShipping_IsCaseInsensitive_ForCountryCode()
    {
        // Act
        var result = _service.QualifiesForFreeShipping(500m, "se");

        // Assert
        Assert.True(result);
    }

    #endregion

    #region CalculateEffectiveDiscountRate Tests

    [Fact]
    public void CalculateEffectiveDiscountRate_CalculatesCorrectly_WithValidInputs()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(1000m, 800m);

        // Assert
        Assert.Equal(20m, result); // 20% discount
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_ReturnsZero_WhenOriginalAmountIsZero()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(0m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_ReturnsZero_WhenOriginalAmountIsNegative()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(-100m, 50m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_TreatsNegativeDiscountedAmount_AsZero()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(1000m, -100m);

        // Assert
        Assert.Equal(100m, result); // 100% discount
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_ReturnsZero_WhenDiscountedAmountExceedsOriginal()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(100m, 200m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_Returns100_WhenDiscountedAmountIsZero()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(1000m, 0m);

        // Assert
        Assert.Equal(100m, result); // 100% discount
    }

    [Fact]
    public void CalculateEffectiveDiscountRate_HandlesDecimalResults_WithRounding()
    {
        // Act
        var result = _service.CalculateEffectiveDiscountRate(333m, 300m);

        // Assert
        Assert.Equal(9.91m, result); // 33/333 = 9.9099... rounded to 9.91
    }

    #endregion

    #region VAT Calculation Tests

    [Fact]
    public void CalculateVAT_ExtractsVATCorrectly_FromInclusivePrice()
    {
        // Act
        var result = _service.CalculateVAT(125m); // Price including 25% VAT

        // Assert
        Assert.Equal(25m, result); // VAT portion
    }

    [Fact]
    public void RemoveVAT_CalculatesNetAmount_FromInclusivePrice()
    {
        // Act
        var result = _service.RemoveVAT(125m);

        // Assert
        Assert.Equal(100m, result); // Original amount before VAT
    }

    [Fact]
    public void AddVAT_CalculatesInclusivePrice_FromNetAmount()
    {
        // Act
        var result = _service.AddVAT(100m);

        // Assert
        Assert.Equal(125m, result); // With 25% VAT added
    }

    [Fact]
    public void VATCalculations_AreConsistent_WhenChained()
    {
        // Arrange
        var originalAmount = 100m;

        // Act
        var withVAT = _service.AddVAT(originalAmount);
        var backToOriginal = _service.RemoveVAT(withVAT);

        // Assert
        Assert.Equal(originalAmount, backToOriginal);
    }

    [Fact]
    public void CalculateVAT_HandlesZeroAmount_Correctly()
    {
        // Act
        var result = _service.CalculateVAT(0m);

        // Assert
        Assert.Equal(0m, result);
    }

    #endregion

    #region IsWholeAmount Tests

    [Fact]
    public void IsWholeAmount_ReturnsTrue_ForWholeNumber()
    {
        // Act
        var result = _service.IsWholeAmount(100m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWholeAmount_ReturnsFalse_ForDecimalNumber()
    {
        // Act
        var result = _service.IsWholeAmount(100.50m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWholeAmount_ReturnsTrue_ForZero()
    {
        // Act
        var result = _service.IsWholeAmount(0m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWholeAmount_ReturnsTrue_ForNegativeWholeNumber()
    {
        // Act
        var result = _service.IsWholeAmount(-100m);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region CalculateBulkDiscount Tests

    [Fact]
    public void CalculateBulkDiscount_ReturnsZero_WhenQuantityLessThan10()
    {
        // Act
        var result = _service.CalculateBulkDiscount(100m, 9);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateBulkDiscount_Returns5Percent_WhenQuantity10To49()
    {
        // Act
        var result = _service.CalculateBulkDiscount(100m, 10);

        // Assert
        Assert.Equal(50m, result); // 5% of 1000 (100 * 10)
    }

    [Fact]
    public void CalculateBulkDiscount_Returns10Percent_WhenQuantity50To99()
    {
        // Act
        var result = _service.CalculateBulkDiscount(100m, 50);

        // Assert
        Assert.Equal(500m, result); // 10% of 5000 (100 * 50)
    }

    [Fact]
    public void CalculateBulkDiscount_Returns15Percent_WhenQuantity100OrMore()
    {
        // Act
        var result = _service.CalculateBulkDiscount(100m, 100);

        // Assert
        Assert.Equal(1500m, result); // 15% of 10000 (100 * 100)
    }

    [Fact]
    public void CalculateBulkDiscount_UsesHighestTier_WhenQualified()
    {
        // Act
        var result = _service.CalculateBulkDiscount(100m, 150);

        // Assert
        Assert.Equal(2250m, result); // 15% of 15000 (100 * 150)
    }

    [Fact]
    public void CalculateBulkDiscount_WorksAtBoundaries_Correctly()
    {
        // Act
        var resultAt49 = _service.CalculateBulkDiscount(100m, 49);
        var resultAt50 = _service.CalculateBulkDiscount(100m, 50);
        var resultAt99 = _service.CalculateBulkDiscount(100m, 99);
        var resultAt100 = _service.CalculateBulkDiscount(100m, 100);

        // Assert
        Assert.Equal(245m, resultAt49);   // 5% of 4900
        Assert.Equal(500m, resultAt50);   // 10% of 5000
        Assert.Equal(990m, resultAt99);   // 10% of 9900
        Assert.Equal(1500m, resultAt100); // 15% of 10000
    }

    #endregion

    #region CalculateLoyaltyDiscount Tests

    [Fact]
    public void CalculateLoyaltyDiscount_ReturnsZero_WhenLessThan5Orders()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(1000m, 4);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateLoyaltyDiscount_Returns5Percent_When5To9Orders()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(1000m, 5);

        // Assert
        Assert.Equal(50m, result); // 5% of 1000
    }

    [Fact]
    public void CalculateLoyaltyDiscount_Returns10Percent_When10To24Orders()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(1000m, 10);

        // Assert
        Assert.Equal(100m, result); // 10% of 1000
    }

    [Fact]
    public void CalculateLoyaltyDiscount_Returns15Percent_When25To49Orders()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(1000m, 25);

        // Assert
        Assert.Equal(150m, result); // 15% of 1000
    }

    [Fact]
    public void CalculateLoyaltyDiscount_Returns20Percent_When50OrMoreOrders()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(1000m, 50);

        // Assert
        Assert.Equal(200m, result); // 20% of 1000
    }

    [Fact]
    public void CalculateLoyaltyDiscount_CapsAt500_WhenDiscountExceedsMax()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(10000m, 50);

        // Assert
        Assert.Equal(500m, result); // Would be 2000 (20%), but capped at 500
    }

    [Fact]
    public void CalculateLoyaltyDiscount_DoesNotCap_WhenDiscountBelowMax()
    {
        // Act
        var result = _service.CalculateLoyaltyDiscount(2000m, 50);

        // Assert
        Assert.Equal(400m, result); // 20% of 2000, below 500 cap
    }

    [Fact]
    public void CalculateLoyaltyDiscount_WorksAtBoundaries_Correctly()
    {
        // Act
        var resultAt4 = _service.CalculateLoyaltyDiscount(1000m, 4);
        var resultAt5 = _service.CalculateLoyaltyDiscount(1000m, 5);
        var resultAt9 = _service.CalculateLoyaltyDiscount(1000m, 9);
        var resultAt10 = _service.CalculateLoyaltyDiscount(1000m, 10);
        var resultAt24 = _service.CalculateLoyaltyDiscount(1000m, 24);
        var resultAt25 = _service.CalculateLoyaltyDiscount(1000m, 25);
        var resultAt49 = _service.CalculateLoyaltyDiscount(1000m, 49);
        var resultAt50 = _service.CalculateLoyaltyDiscount(1000m, 50);

        // Assert
        Assert.Equal(0m, resultAt4);     // No discount
        Assert.Equal(50m, resultAt5);    // 5%
        Assert.Equal(50m, resultAt9);    // 5%
        Assert.Equal(100m, resultAt10);  // 10%
        Assert.Equal(100m, resultAt24);  // 10%
        Assert.Equal(150m, resultAt25);  // 15%
        Assert.Equal(150m, resultAt49);  // 15%
        Assert.Equal(200m, resultAt50);  // 20%
    }

    #endregion
}
