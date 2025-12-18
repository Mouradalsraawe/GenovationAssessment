using FluentAssertions;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Services;
using Genovation.Assessment.Infrastructure.Entities;
using Genovation.Assessment.Infrastructure.Repositories;
using Moq;

namespace Genovation.Assessment.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IGenericRepository<Product>> _mockRepo;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _mockRepo = new Mock<IGenericRepository<Product>>();
        _sut = new ProductService(_mockRepo.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WhenProductsExist_ReturnsAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "Product 1", Description = "Desc 1", Price = 10.00m },
            new() { Id = Guid.NewGuid(), Name = "Product 2", Description = "Desc 2", Price = 20.00m }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(products);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.Name == "Product 1");
        result.Should().Contain(p => p.Name == "Product 2");
    }

    [Fact]
    public async Task GetAllAsync_WhenNoProducts_ReturnsEmptyList()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    #endregion

    #region GetAsync Tests

    [Fact]
    public async Task GetAsync_WhenProductExists_ReturnsProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Name = "Test Product", Price = 15.00m };
        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync(product);

        // Act
        var result = await _sut.GetAsync(productId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(productId);
        result.Name.Should().Be("Test Product");
        result.Price.Should().Be(15.00m);
    }

    [Fact]
    public async Task GetAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync((Product?)null);

        // Act
        var result = await _sut.GetAsync(productId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_WithValidDto_CreatesAndReturnsProduct()
    {
        // Arrange
        var createDto = new CreateProductDto("New Product", "Description", 25.00m);
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("New Product");
        result.Description.Should().Be("Description");
        result.Price.Should().Be(25.00m);
        result.Id.Should().NotBeEmpty();

        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithNullDescription_CreatesProductSuccessfully()
    {
        // Arrange
        var createDto = new CreateProductDto("Product Without Description", null, 30.00m);
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.CreateAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Product Without Description");
        result.Description.Should().BeNull();
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WhenProductExists_UpdatesAndReturnsTrue()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Name = "Old Name", Price = 10.00m };
        var updateDto = new UpdateProductDto("New Name", "New Desc", 20.00m);

        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync(existingProduct);
        _mockRepo.Setup(r => r.Update(It.IsAny<Product>()));
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(productId, updateDto);

        // Assert
        result.Should().BeTrue();
        existingProduct.Name.Should().Be("New Name");
        existingProduct.Description.Should().Be("New Desc");
        existingProduct.Price.Should().Be(20.00m);

        _mockRepo.Verify(r => r.Update(existingProduct), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var updateDto = new UpdateProductDto("Name", "Desc", 10.00m);
        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync((Product?)null);

        // Act
        var result = await _sut.UpdateAsync(productId, updateDto);

        // Assert
        result.Should().BeFalse();
        _mockRepo.Verify(r => r.Update(It.IsAny<Product>()), Times.Never);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WhenProductExists_DeletesAndReturnsTrue()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var existingProduct = new Product { Id = productId, Name = "To Delete" };

        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync(existingProduct);
        _mockRepo.Setup(r => r.Remove(existingProduct));
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.DeleteAsync(productId);

        // Assert
        result.Should().BeTrue();
        _mockRepo.Verify(r => r.Remove(existingProduct), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var productId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetAsync(productId)).ReturnsAsync((Product?)null);

        // Act
        var result = await _sut.DeleteAsync(productId);

        // Assert
        result.Should().BeFalse();
        _mockRepo.Verify(r => r.Remove(It.IsAny<Product>()), Times.Never);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    #endregion
}

