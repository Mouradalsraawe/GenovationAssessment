using FluentAssertions;
using Genovation.Assessment.Api.Controllers;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Genovation.Assessment.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _mockService;
    private readonly ProductsController _sut;

    public ProductsControllerTests()
    {
        _mockService = new Mock<IProductService>();
        _sut = new ProductsController(_mockService.Object);
    }

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsOkWithProducts()
    {
        // Arrange
        var products = new List<ProductDto>
        {
            new(Guid.NewGuid(), "Product 1", "Desc 1", 10.00m, DateTime.UtcNow),
            new(Guid.NewGuid(), "Product 2", "Desc 2", 20.00m, DateTime.UtcNow)
        };
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(products);

        // Act
        var result = await _sut.GetAll();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedProducts = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
        returnedProducts.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_WhenNoProducts_ReturnsOkWithEmptyList()
    {
        // Arrange
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<ProductDto>());

        // Act
        var result = await _sut.GetAll();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedProducts = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductDto>>().Subject;
        returnedProducts.Should().BeEmpty();
    }

    #endregion

    #region Get Tests

    [Fact]
    public async Task Get_WhenProductExists_ReturnsOkWithProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new ProductDto(productId, "Test Product", "Description", 15.00m, DateTime.UtcNow);
        _mockService.Setup(s => s.GetAsync(productId)).ReturnsAsync(product);

        // Act
        var result = await _sut.Get(productId);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedProduct = okResult.Value.Should().BeOfType<ProductDto>().Subject;
        returnedProduct.Id.Should().Be(productId);
        returnedProduct.Name.Should().Be("Test Product");
    }

    [Fact]
    public async Task Get_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.GetAsync(productId)).ReturnsAsync((ProductDto?)null);

        // Act
        var result = await _sut.Get(productId);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    #endregion

    #region Create Tests

    [Fact]
    public async Task Create_WithValidDto_ReturnsCreatedAtAction()
    {
        // Arrange
        var createDto = new CreateProductDto("New Product", "Description", 25.00m);
        var createdProduct = new ProductDto(Guid.NewGuid(), "New Product", "Description", 25.00m, DateTime.UtcNow);
        _mockService.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(createdProduct);

        // Act
        var result = await _sut.Create(createDto);

        // Assert
        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be("Get");
        createdResult.RouteValues!["id"].Should().Be(createdProduct.Id);
        
        var returnedProduct = createdResult.Value.Should().BeOfType<ProductDto>().Subject;
        returnedProduct.Name.Should().Be("New Product");
    }

    [Fact]
    public async Task Create_CallsServiceWithCorrectDto()
    {
        // Arrange
        var createDto = new CreateProductDto("Product", "Desc", 10.00m);
        var createdProduct = new ProductDto(Guid.NewGuid(), "Product", "Desc", 10.00m, DateTime.UtcNow);
        _mockService.Setup(s => s.CreateAsync(It.IsAny<CreateProductDto>())).ReturnsAsync(createdProduct);

        // Act
        await _sut.Create(createDto);

        // Assert
        _mockService.Verify(s => s.CreateAsync(It.Is<CreateProductDto>(dto => 
            dto.Name == "Product" && 
            dto.Description == "Desc" && 
            dto.Price == 10.00m)), Times.Once);
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_WhenProductExists_ReturnsNoContent()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var updateDto = new UpdateProductDto("Updated Name", "Updated Desc", 30.00m);
        _mockService.Setup(s => s.UpdateAsync(productId, updateDto)).ReturnsAsync(true);

        // Act
        var result = await _sut.Update(productId, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Update_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var updateDto = new UpdateProductDto("Name", "Desc", 10.00m);
        _mockService.Setup(s => s.UpdateAsync(productId, updateDto)).ReturnsAsync(false);

        // Act
        var result = await _sut.Update(productId, updateDto);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Update_CallsServiceWithCorrectParameters()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var updateDto = new UpdateProductDto("Name", "Desc", 15.00m);
        _mockService.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UpdateProductDto>())).ReturnsAsync(true);

        // Act
        await _sut.Update(productId, updateDto);

        // Assert
        _mockService.Verify(s => s.UpdateAsync(productId, updateDto), Times.Once);
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_WhenProductExists_ReturnsNoContent()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(productId)).ReturnsAsync(true);

        // Act
        var result = await _sut.Delete(productId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(productId)).ReturnsAsync(false);

        // Act
        var result = await _sut.Delete(productId);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Delete_CallsServiceWithCorrectId()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        // Act
        await _sut.Delete(productId);

        // Assert
        _mockService.Verify(s => s.DeleteAsync(productId), Times.Once);
    }

    #endregion
}

