using Webshop.Core.DTOs;
using Webshop.Core.Validation;

namespace Webshop.Core.UnitTests.Validation;

[Trait("Category", "Unit")]
public class CreateOrderItemDtoValidatorTests
{
    private readonly CreateOrderItemDtoValidator _validator;

    public CreateOrderItemDtoValidatorTests()
    {
        _validator = new CreateOrderItemDtoValidator();
    }

    #region Validate - General

    [Fact]
    public void Validate_WithNullDto_ReturnsInvalidResult()
    {
        // Act
        var result = _validator.Validate(null!);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Order item is required", result.Errors);
    }

    [Fact]
    public void Validate_WithValidDto_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, 5);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    #endregion

    #region ValidateProductId

    [Fact]
    public void Validate_WithZeroProductId_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(0, 1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product ID must be greater than zero", result.Errors);
    }

    [Fact]
    public void Validate_WithNegativeProductId_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(-1, 1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product ID must be greater than zero", result.Errors);
    }

    [Fact]
    public void Validate_WithProductIdOutOfRange_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(int.MaxValue - 500, 1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product ID is out of valid range", result.Errors);
    }

    [Fact]
    public void Validate_WithValidProductId_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(100, 1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateQuantity

    [Fact]
    public void Validate_WithZeroQuantity_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, 0);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Quantity must be at least 1", result.Errors);
    }

    [Fact]
    public void Validate_WithNegativeQuantity_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, -5);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Quantity must be at least 1", result.Errors);
    }

    [Fact]
    public void Validate_WithQuantityExceedingMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, 1001);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Quantity cannot exceed 1000", result.Errors);
    }

    [Fact]
    public void Validate_WithQuantityAtMaximum_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, 1000);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithQuantityAtMinimum_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderItemDto(1, 1);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region IsValidQuantity

    [Fact]
    public void IsValidQuantity_WithValidQuantity_ReturnsTrue()
    {
        // Act
        var result = _validator.IsValidQuantity(50);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidQuantity_WithZeroQuantity_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidQuantity(0);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidQuantity_WithNegativeQuantity_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidQuantity(-10);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidQuantity_WithQuantityExceedingMaximum_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidQuantity(1001);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidQuantity_WithQuantityAtBoundaries_ReturnsTrue()
    {
        // Act & Assert
        Assert.True(_validator.IsValidQuantity(1));
        Assert.True(_validator.IsValidQuantity(1000));
    }

    #endregion

    #region IsValidProductId

    [Fact]
    public void IsValidProductId_WithValidProductId_ReturnsTrue()
    {
        // Act
        var result = _validator.IsValidProductId(100);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidProductId_WithZeroProductId_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidProductId(0);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidProductId_WithNegativeProductId_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidProductId(-1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidProductId_WithProductIdOutOfRange_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidProductId(int.MaxValue - 500);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidProductId_WithProductIdAtUpperBoundary_ReturnsTrue()
    {
        // Act
        var result = _validator.IsValidProductId(int.MaxValue - 1000);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Multiple Errors

    [Fact]
    public void Validate_WithMultipleErrors_ReturnsAllErrors()
    {
        // Arrange
        var dto = new CreateOrderItemDto(-1, 0);

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product ID must be greater than zero", result.Errors);
        Assert.Contains("Quantity must be at least 1", result.Errors);
        Assert.Equal(2, result.Errors.Count);
    }

    #endregion
}
