using Microsoft.AspNetCore.Mvc;
using Moq;
using Webshop.Api.Controllers;
using Webshop.Core.Abstractions;
using Webshop.Infrastructure.Services;

namespace Webshop.Api.UnitTests.Controllers;

[Trait("Category", "Unit")]
public class DiscountsControllerTests
{
    private readonly Mock<IDiscountService> _mockDiscountService;
    private readonly DiscountsController _controller;

    public DiscountsControllerTests()
    {
        _mockDiscountService = new Mock<IDiscountService>();
        _controller = new DiscountsController(_mockDiscountService.Object);
    }

    #region ValidateCode

    [Fact]
    public async Task ValidateCode_ReturnsOkResult_WithValidCode()
    {
        // Arrange
        var code = "SAVE10";
        var subtotal = 100m;
        var result = new DiscountResult(true, 10m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var properties = value.GetType().GetProperties();
        var validProp = properties.FirstOrDefault(p => p.Name == "valid");
        var discountAmountProp = properties.FirstOrDefault(p => p.Name == "discountAmount");
        var codeProp = properties.FirstOrDefault(p => p.Name == "code");
        
        Assert.NotNull(validProp);
        Assert.NotNull(discountAmountProp);
        Assert.NotNull(codeProp);
        
        Assert.True((bool)validProp.GetValue(value)!);
        Assert.Equal(10m, (decimal)discountAmountProp.GetValue(value)!);
        Assert.Equal("SAVE10", (string)codeProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsNull()
    {
        // Act
        var result = await _controller.ValidateCode(null!, 100m, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Code is required", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsEmpty()
    {
        // Act
        var result = await _controller.ValidateCode("", 100m, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Code is required", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsWhitespace()
    {
        // Act
        var result = await _controller.ValidateCode("   ", 100m, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Code is required", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsInvalid()
    {
        // Arrange
        var code = "INVALID";
        var subtotal = 100m;
        var result = new DiscountResult(false, 0m, "Discount code does not exist", null);

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Discount code does not exist", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsExpired()
    {
        // Arrange
        var code = "EXPIRED";
        var subtotal = 100m;
        var result = new DiscountResult(false, 0m, "Discount code has expired", null);

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Discount code has expired", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenCodeIsNotActive()
    {
        // Arrange
        var code = "INACTIVE";
        var subtotal = 100m;
        var result = new DiscountResult(false, 0m, "Discount code is not active", null);

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Discount code is not active", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_ReturnsBadRequest_WhenUsageLimitReached()
    {
        // Arrange
        var code = "MAXED";
        var subtotal = 100m;
        var result = new DiscountResult(false, 0m, "Discount code has reached its usage limit", null);

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult);
        var value = badRequestResult.Value;
        Assert.NotNull(value);
        
        var errorProp = value.GetType().GetProperty("error");
        Assert.NotNull(errorProp);
        Assert.Equal("Discount code has reached its usage limit", errorProp.GetValue(value));
    }

    [Fact]
    public async Task ValidateCode_WithPercentageDiscount_ReturnsCorrectAmount()
    {
        // Arrange
        var code = "SAVE20";
        var subtotal = 200m;
        var result = new DiscountResult(true, 40m, null, "SAVE20");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var discountAmountProp = value.GetType().GetProperty("discountAmount");
        Assert.NotNull(discountAmountProp);
        Assert.Equal(40m, (decimal)discountAmountProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_WithFixedDiscount_ReturnsCorrectAmount()
    {
        // Arrange
        var code = "FREESHIP";
        var subtotal = 100m;
        var result = new DiscountResult(true, 50m, null, "FREESHIP");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var discountAmountProp = value.GetType().GetProperty("discountAmount");
        Assert.NotNull(discountAmountProp);
        Assert.Equal(50m, (decimal)discountAmountProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_WithZeroSubtotal_ReturnsZeroDiscount()
    {
        // Arrange
        var code = "SAVE10";
        var subtotal = 0m;
        var result = new DiscountResult(true, 0m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var discountAmountProp = value.GetType().GetProperty("discountAmount");
        Assert.NotNull(discountAmountProp);
        Assert.Equal(0m, (decimal)discountAmountProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_WithLargeSubtotal_ReturnsCorrectDiscount()
    {
        // Arrange
        var code = "SAVE10";
        var subtotal = 10000m;
        var result = new DiscountResult(true, 1000m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var discountAmountProp = value.GetType().GetProperty("discountAmount");
        Assert.NotNull(discountAmountProp);
        Assert.Equal(1000m, (decimal)discountAmountProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_IsCaseInsensitive()
    {
        // Arrange
        var code = "save10";
        var subtotal = 100m;
        var result = new DiscountResult(true, 10m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        var actionResult = await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult);
        var value = okResult.Value;
        Assert.NotNull(value);
        
        var codeProp = value.GetType().GetProperty("code");
        Assert.NotNull(codeProp);
        Assert.Equal("SAVE10", (string)codeProp.GetValue(value)!);
    }

    [Fact]
    public async Task ValidateCode_CallsServiceOnce()
    {
        // Arrange
        var code = "SAVE10";
        var subtotal = 100m;
        var result = new DiscountResult(true, 10m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        // Act
        await _controller.ValidateCode(code, subtotal, CancellationToken.None);

        // Assert
        _mockDiscountService.Verify(x => x.ApplyDiscountAsync(code, subtotal, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ValidateCode_PassesCancellationToken()
    {
        // Arrange
        var cancellationToken = new CancellationToken();
        var code = "SAVE10";
        var subtotal = 100m;
        var result = new DiscountResult(true, 10m, null, "SAVE10");

        _mockDiscountService
            .Setup(x => x.ApplyDiscountAsync(code, subtotal, cancellationToken))
            .ReturnsAsync(result);

        // Act
        await _controller.ValidateCode(code, subtotal, cancellationToken);

        // Assert
        _mockDiscountService.Verify(x => x.ApplyDiscountAsync(code, subtotal, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task ValidateCode_DoesNotCallService_WhenCodeIsNull()
    {
        // Act
        await _controller.ValidateCode(null!, 100m, CancellationToken.None);

        // Assert
        _mockDiscountService.Verify(x => x.ApplyDiscountAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCode_DoesNotCallService_WhenCodeIsEmpty()
    {
        // Act
        await _controller.ValidateCode("", 100m, CancellationToken.None);

        // Assert
        _mockDiscountService.Verify(x => x.ApplyDiscountAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCode_DoesNotCallService_WhenCodeIsWhitespace()
    {
        // Act
        await _controller.ValidateCode("   ", 100m, CancellationToken.None);

        // Assert
        _mockDiscountService.Verify(x => x.ApplyDiscountAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
