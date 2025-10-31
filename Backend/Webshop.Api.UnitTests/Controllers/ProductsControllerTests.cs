using Microsoft.AspNetCore.Mvc;
using Moq;
using Webshop.Api.Controllers;
using Webshop.Core.Abstractions;
using Webshop.Core.DTOs;

namespace Webshop.Api.UnitTests.Controllers;

[Trait("Category", "Unit")]
public class ProductsControllerTests
{
    private readonly Mock<IProductService> _mockProductService;
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _mockProductService = new Mock<IProductService>();
        _controller = new ProductsController(_mockProductService.Object);
    }

    #region GetAll

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithAllProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20),
            new ProductDto(3, "Product 3", "Description 3", 300m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.Equal(3, returnedProducts.Count());
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithEmptyList_WhenNoProducts()
    {
        // Arrange
        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductDto>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.Empty(returnedProducts);
    }

    [Fact]
    public async Task GetAll_WithSearchTerm_ReturnsFilteredProducts_ByName()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt", "Cotton tee", 100m, 10),
            new ProductDto(2, "Hoodie", "Warm hoodie", 200m, 20),
            new ProductDto(3, "Shirt Jacket", "Denim shirt", 300m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "shirt");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
        Assert.Contains(returnedProducts, p => p.Name == "T-Shirt");
        Assert.Contains(returnedProducts, p => p.Name == "Shirt Jacket");
    }

    [Fact]
    public async Task GetAll_WithSearchTerm_ReturnsFilteredProducts_ByDescription()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt", "Cotton tee", 100m, 10),
            new ProductDto(2, "Hoodie", "Warm cotton hoodie", 200m, 20),
            new ProductDto(3, "Jacket", "Denim jacket", 300m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "cotton");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
        Assert.Contains(returnedProducts, p => p.Name == "T-Shirt");
        Assert.Contains(returnedProducts, p => p.Name == "Hoodie");
    }

    [Fact]
    public async Task GetAll_WithSearchTerm_IsCaseInsensitive()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt", "Cotton tee", 100m, 10),
            new ProductDto(2, "Hoodie", "Warm hoodie", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "T-SHIRT");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Single(returnedProducts);
        Assert.Equal("T-Shirt", returnedProducts[0].Name);
    }

    [Fact]
    public async Task GetAll_WithSearchTerm_ReturnsEmpty_WhenNoMatches()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt", "Cotton tee", 100m, 10),
            new ProductDto(2, "Hoodie", "Warm hoodie", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "nonexistent");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.Empty(returnedProducts);
    }

    [Fact]
    public async Task GetAll_WithSearchTerm_HandlesNullDescription()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt", null, 100m, 10),
            new ProductDto(2, "Hoodie", "Warm hoodie", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "shirt");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Single(returnedProducts);
        Assert.Equal("T-Shirt", returnedProducts[0].Name);
    }

    [Fact]
    public async Task GetAll_WithMinPrice_ReturnsFilteredProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20),
            new ProductDto(3, "Product 3", "Description 3", 300m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(minPrice: 200m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
        Assert.All(returnedProducts, p => Assert.True(p.Price >= 200m));
    }

    [Fact]
    public async Task GetAll_WithMaxPrice_ReturnsFilteredProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20),
            new ProductDto(3, "Product 3", "Description 3", 300m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(maxPrice: 200m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
        Assert.All(returnedProducts, p => Assert.True(p.Price <= 200m));
    }

    [Fact]
    public async Task GetAll_WithPriceRange_ReturnsFilteredProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20),
            new ProductDto(3, "Product 3", "Description 3", 300m, 30),
            new ProductDto(4, "Product 4", "Description 4", 400m, 40)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(minPrice: 150m, maxPrice: 350m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
        Assert.All(returnedProducts, p => Assert.True(p.Price >= 150m && p.Price <= 350m));
    }

    [Fact]
    public async Task GetAll_WithPriceRange_ReturnsEmpty_WhenNoProductsInRange()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(minPrice: 500m, maxPrice: 1000m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.Empty(returnedProducts);
    }

    [Fact]
    public async Task GetAll_WithAllFilters_ReturnsFilteredProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "T-Shirt Blue", "Cotton tee", 100m, 10),
            new ProductDto(2, "T-Shirt Red", "Cotton tee", 150m, 20),
            new ProductDto(3, "T-Shirt Green", "Cotton tee", 200m, 30),
            new ProductDto(4, "Hoodie Blue", "Warm hoodie", 250m, 40)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "t-shirt", minPrice: 120m, maxPrice: 180m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Single(returnedProducts);
        Assert.Equal("T-Shirt Red", returnedProducts[0].Name);
    }

    [Fact]
    public async Task GetAll_WithWhitespaceSearch_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(search: "   ");

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
    }

    [Fact]
    public async Task GetAll_WithZeroMinPrice_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 0m, 10),
            new ProductDto(2, "Product 2", "Description 2", 100m, 20),
            new ProductDto(3, "Product 3", "Description 3", 200m, 30)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(minPrice: 0m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(3, returnedProducts.Count);
    }

    [Fact]
    public async Task GetAll_WithNegativeMinPrice_FiltersCorrectly()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new ProductDto(1, "Product 1", "Description 1", 100m, 10),
            new ProductDto(2, "Product 2", "Description 2", 200m, 20)
        };

        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act
        var result = await _controller.GetAll(minPrice: -100m);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProducts = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(2, returnedProducts.Count);
    }

    [Fact]
    public async Task GetAll_CallsServiceOnce()
    {
        // Arrange
        _mockProductService
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductDto>());

        // Act
        await _controller.GetAll();

        // Assert
        _mockProductService.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAll_PassesCancellationToken()
    {
        // Arrange
        var cancellationToken = new CancellationToken();
        _mockProductService
            .Setup(x => x.GetAllAsync(cancellationToken))
            .ReturnsAsync(new List<ProductDto>());

        // Act
        await _controller.GetAll(cancellationToken: cancellationToken);

        // Assert
        _mockProductService.Verify(x => x.GetAllAsync(cancellationToken), Times.Once);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetById_ReturnsOkResult_WithProduct_WhenProductExists()
    {
        // Arrange
        var productId = 1;
        var product = new ProductDto(productId, "Test Product", "Test Description", 99.99m, 10);

        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(productId, returnedProduct.Id);
        Assert.Equal("Test Product", returnedProduct.Name);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
    {
        // Arrange
        var productId = 999;

        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_WithZeroId_ReturnsNotFound()
    {
        // Arrange
        _mockProductService
            .Setup(x => x.GetByIdAsync(0, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _controller.GetById(0, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_WithNegativeId_ReturnsNotFound()
    {
        // Arrange
        _mockProductService
            .Setup(x => x.GetByIdAsync(-1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _controller.GetById(-1, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_CallsServiceOnce()
    {
        // Arrange
        var productId = 1;
        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProductDto?)null);

        // Act
        await _controller.GetById(productId, CancellationToken.None);

        // Assert
        _mockProductService.Verify(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_PassesCancellationToken()
    {
        // Arrange
        var productId = 1;
        var cancellationToken = new CancellationToken();
        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, cancellationToken))
            .ReturnsAsync((ProductDto?)null);

        // Act
        await _controller.GetById(productId, cancellationToken);

        // Assert
        _mockProductService.Verify(x => x.GetByIdAsync(productId, cancellationToken), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsProductWithNullDescription()
    {
        // Arrange
        var productId = 1;
        var product = new ProductDto(productId, "Test Product", null, 99.99m, 10);

        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Null(returnedProduct.Description);
    }

    [Fact]
    public async Task GetById_ReturnsProductWithZeroStock()
    {
        // Arrange
        var productId = 1;
        var product = new ProductDto(productId, "Test Product", "Description", 99.99m, 0);

        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(0, returnedProduct.Stock);
    }

    [Fact]
    public async Task GetById_ReturnsProductWithDecimalPrice()
    {
        // Arrange
        var productId = 1;
        var product = new ProductDto(productId, "Test Product", "Description", 99.95m, 10);

        _mockProductService
            .Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _controller.GetById(productId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(99.95m, returnedProduct.Price);
    }

    #endregion
}
