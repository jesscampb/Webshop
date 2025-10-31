using Webshop.Core.DTOs;
using Webshop.Core.Validation;

namespace Webshop.Core.UnitTests.Validation;

[Trait("Category", "Unit")]
public class CreateOrderDtoValidatorTests
{
    private readonly CreateOrderDtoValidator _validator;

    public CreateOrderDtoValidatorTests()
    {
        _validator = new CreateOrderDtoValidator();
    }

    #region Validate - General

    [Fact]
    public void Validate_WithNullDto_ReturnsInvalidResult()
    {
        // Act
        var result = _validator.Validate(null!);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Order data is required", result.Errors);
    }

    [Fact]
    public void Validate_WithValidDto_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    #endregion

    #region ValidateCustomerName

    [Fact]
    public void Validate_WithNullCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            null!,
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithWhitespaceCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "   ",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name is required", result.Errors);
    }

    [Fact]
    public void Validate_WithTooShortCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "A",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name must be at least 2 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            new string('A', 101),
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name cannot exceed 100 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithLeadingWhitespaceInCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            " John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name cannot start or end with whitespace", result.Errors);
    }

    [Fact]
    public void Validate_WithTrailingWhitespaceInCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe ",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name cannot start or end with whitespace", result.Errors);
    }

    [Fact]
    public void Validate_WithInvalidCharactersInCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John@Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name contains invalid characters", result.Errors);
    }

    [Fact]
    public void Validate_WithAllNumbersCustomerName_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "12345",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name cannot be only numbers", result.Errors);
    }

    [Fact]
    public void Validate_WithValidCustomerNameWithHyphen_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "Mary-Jane Watson",
            "mary@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithValidCustomerNameWithApostrophe_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "O'Brien",
            "obrien@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithValidCustomerNameWithInternationalCharacters_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "José García",
            "jose@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region ValidateCustomerEmail

    [Fact]
    public void Validate_WithNullCustomerEmail_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            null!,
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer email is required", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyCustomerEmail_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer email is required", result.Errors);
    }

    [Fact]
    public void Validate_WithWhitespaceCustomerEmail_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "   ",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer email is required", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongCustomerEmail_ReturnsInvalidResult()
    {
        // Arrange
        var longEmail = new string('a', 250) + "@test.com";
        var dto = new CreateOrderDto(
            "John Doe",
            longEmail,
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Email cannot exceed 256 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithInvalidEmailFormat_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "invalid-email",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Invalid email format", result.Errors);
    }

    [Fact]
    public void Validate_WithEmailMissingAtSymbol_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "johndoe.example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Invalid email format", result.Errors);
    }

    [Fact]
    public void Validate_WithEmailMissingDomain_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Invalid email format", result.Errors);
    }

    [Fact]
    public void Validate_WithEmailWithConsecutiveDots_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john..doe@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Email cannot contain consecutive dots", result.Errors);
    }

    [Fact]
    public void Validate_WithEmailStartingWithDot_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            ".john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Email cannot start or end with a dot", result.Errors);
    }

    [Fact]
    public void Validate_WithEmailEndingWithDot_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com.",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Email cannot start or end with a dot", result.Errors);
    }

    #endregion

    #region ValidateItems

    [Fact]
    public void Validate_WithNullItems_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            null!
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Order must contain at least one item", result.Errors);
    }

    [Fact]
    public void Validate_WithEmptyItems_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>()
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Order must contain at least one item", result.Errors);
    }

    [Fact]
    public void Validate_WithTooManyItems_ReturnsInvalidResult()
    {
        // Arrange
        var items = new List<CreateOrderItemDto>();
        for (int i = 0; i < 51; i++)
        {
            items.Add(new CreateOrderItemDto(i + 1, 1));
        }

        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            items
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Order cannot contain more than 50 items", result.Errors);
    }

    [Fact]
    public void Validate_WithInvalidProductId_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(0, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Item at position 0 has invalid product ID: 0", result.Errors);
    }

    [Fact]
    public void Validate_WithNegativeProductId_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(-1, 1) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Item at position 0 has invalid product ID: -1", result.Errors);
    }

    [Fact]
    public void Validate_WithInvalidQuantity_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 0) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Item at position 0 has invalid quantity: 0", result.Errors);
    }

    [Fact]
    public void Validate_WithNegativeQuantity_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, -5) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Item at position 0 has invalid quantity: -5", result.Errors);
    }

    [Fact]
    public void Validate_WithQuantityExceedingMaximum_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1001) }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Item at position 0 quantity exceeds maximum allowed (1000)", result.Errors);
    }

    [Fact]
    public void Validate_WithDuplicateProductIds_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto>
            {
                new CreateOrderItemDto(1, 1),
                new CreateOrderItemDto(2, 1),
                new CreateOrderItemDto(1, 2)
            }
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Duplicate product IDs found: 1", result.Errors);
    }

    #endregion

    #region ValidateDiscountCode

    [Fact]
    public void Validate_WithNullDiscountCode_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            null
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptyDiscountCode_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            ""
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithTooShortDiscountCode_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "AB"
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be at least 3 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithTooLongDiscountCode_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            new string('A', 51)
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code cannot exceed 50 characters", result.Errors);
    }

    [Fact]
    public void Validate_WithNonAlphanumericDiscountCode_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "SAVE-10"
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code can only contain letters and numbers", result.Errors);
    }

    [Fact]
    public void Validate_WithLowercaseDiscountCode_ReturnsInvalidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "save10"
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Discount code must be uppercase", result.Errors);
    }

    [Fact]
    public void Validate_WithValidDiscountCode_ReturnsValidResult()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "John Doe",
            "john@example.com",
            new List<CreateOrderItemDto> { new CreateOrderItemDto(1, 1) },
            "SAVE10"
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    #endregion

    #region Multiple Errors

    [Fact]
    public void Validate_WithMultipleErrors_ReturnsAllErrors()
    {
        // Arrange
        var dto = new CreateOrderDto(
            "A",
            "invalid-email",
            new List<CreateOrderItemDto>(),
            "ab"
        );

        // Act
        var result = _validator.Validate(dto);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains("Customer name must be at least 2 characters", result.Errors);
        Assert.Contains("Invalid email format", result.Errors);
        Assert.Contains("Order must contain at least one item", result.Errors);
        Assert.Contains("Discount code must be at least 3 characters", result.Errors);
        Assert.True(result.Errors.Count >= 4);
    }

    #endregion
}
