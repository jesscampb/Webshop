using Webshop.Core.Entities;
using Webshop.Core.Validation;

namespace Webshop.Core.UnitTests.Validation;

[Trait("Category", "Unit")]
public class ProductValidatorTests
{
    private readonly ProductValidator _validator;

    public ProductValidatorTests()
    {
        _validator = new ProductValidator();
    }

    #region Validate - General

    [Fact]
    public void Validate_WithNullProduct_ReturnsInvalidResult()
    {
        // Act
        var result = _validator.Validate(null!);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product is required", result.Errors);
    }

    [Fact]
    public void Validate_WithValidProduct_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    #endregion

    #region ValidateName

    [Fact]
    public void Validate_WithNullName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = null!,
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithWhitespaceName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "   ",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithTooShortName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "A",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name must be at least 2 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = new string('A', 201),
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name cannot exceed 200 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithLeadingWhitespaceInName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = " Product Name",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name cannot have leading or trailing whitespace", result.Errors);
    }

    [Fact]
    public void Validate_WithTrailingWhitespaceInName_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Product Name ",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name cannot have leading or trailing whitespace", result.Errors);
    }

    #endregion

    #region ValidateDescription

    [Fact]
    public void Validate_WithNullDescription_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = null!,
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product description is required", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyDescription_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product description is required", result.Errors);
    }

    [Fact]
    public void Validate_WithWhitespaceDescription_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "   ",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product description is required", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongDescription_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = new string('A', 2001),
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product description cannot exceed 2000 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithDescriptionAtMaxLength_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = new string('A', 2000),
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidatePrice

    [Fact]
    public void Validate_WithNegativePrice_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = -10m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product price cannot be negative", result.Errors);
    }

    [Fact]
    public void Validate_WithZeroPrice_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 0m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product price must be at least 0,01 kr", result.Errors);
    }

    [Fact]
    public void Validate_WithPriceBelowMinimum_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 0.001m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product price must be at least 0,01 kr", result.Errors);
    }

    [Fact]
    public void Validate_WithPriceAboveMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 1000001m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Product price cannot exceed"));
    }

    [Fact]
    public void Validate_WithPriceWithMoreThan2Decimals_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.999m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product price can only have up to 2 decimal places", result.Errors);
    }

    [Fact]
    public void Validate_WithMinimumValidPrice_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 0.01m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithMaximumValidPrice_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 1000000m,
            Stock = 10
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateStock

    [Fact]
    public void Validate_WithNegativeStock_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = -1
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Stock cannot be negative", result.Errors);
    }

    [Fact]
    public void Validate_WithStockExceedingMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 100001
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Stock cannot exceed 100000", result.Errors);
    }

    [Fact]
    public void Validate_WithZeroStock_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 0
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithMaximumStock_ReturnsValidResult()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 100000
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region IsValidPrice

    [Fact]
    public void IsValidPrice_WithValidPrice_ReturnsTrue()
    {
        // Act
        var result = _validator.IsValidPrice(99.99m);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsValidPrice_WithPriceBelowMinimum_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidPrice(0.001m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_WithPriceAboveMaximum_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidPrice(1000001m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_WithMoreThan2Decimals_ReturnsFalse()
    {
        // Act
        var result = _validator.IsValidPrice(99.999m);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsValidPrice_WithBoundaryPrices_ReturnsTrue()
    {
        // Act & Assert
        Assert.True(_validator.IsValidPrice(0.01m));
        Assert.True(_validator.IsValidPrice(1000000m));
    }

    #endregion

    #region IsInStock

    [Fact]
    public void IsInStock_WithNullProduct_ReturnsFalse()
    {
        // Act
        var result = _validator.IsInStock(null!);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsInStock_WithZeroStock_ReturnsFalse()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 0
        };

        // Act
        var result = _validator.IsInStock(product);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsInStock_WithPositiveStock_ReturnsTrue()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 5
        };

        // Act
        var result = _validator.IsInStock(product);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region HasSufficientStock

    [Fact]
    public void HasSufficientStock_WithNullProduct_ReturnsFalse()
    {
        // Act
        var result = _validator.HasSufficientStock(null!, 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HasSufficientStock_WithInsufficientStock_ReturnsFalse()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 5
        };

        // Act
        var result = _validator.HasSufficientStock(product, 10);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void HasSufficientStock_WithExactStock_ReturnsTrue()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 5
        };

        // Act
        var result = _validator.HasSufficientStock(product, 5);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void HasSufficientStock_WithMoreThanSufficientStock_ReturnsTrue()
    {
        // Arrange
        var product = new Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10
        };

        // Act
        var result = _validator.HasSufficientStock(product, 5);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Multiple Errors

    [Fact]
    public void Validate_WithMultipleErrors_ReturnsAllErrors()
    {
        // Arrange
        var product = new Product
        {
            Name = "A",
            Description = "",
            Price = -10m,
            Stock = -5
        };

        // Act
        var result = _validator.Validate(product);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Product name must be at least 2 characters", result.Errors);
        Assert.Contains("Product description is required", result.Errors);
        Assert.Contains("Product price cannot be negative", result.Errors);
        Assert.Contains("Stock cannot be negative", result.Errors);
        Assert.True(result.Errors.Count >= 4);
    }

    #endregion
}
