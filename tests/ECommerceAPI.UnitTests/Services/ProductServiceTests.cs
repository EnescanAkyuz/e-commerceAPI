using AutoMapper;
using ECommerceAPI.Application.DTOs.Product;
using ECommerceAPI.Application.DTOs.Common;
using ECommerceAPI.Application.Mappings;
using ECommerceAPI.Application.Services;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;
using Moq;

namespace ECommerceAPI.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly IMapper _mapper;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _service = new ProductService(_unitOfWorkMock.Object, _mapper);
    }

    [Fact]
    public async Task GetProductByIdAsync_ExistingProduct_ReturnsProductDto()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            Stock = 10,
            CategoryId = 1,
            Category = new Category { Id = 1, Name = "Test Category" }
        };

        _unitOfWorkMock.Setup(u => u.Products.GetProductWithCategoryAsync(1))
            .ReturnsAsync(product);

        // Act
        var result = await _service.GetProductByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Product", result.Name);
        Assert.Equal(99.99m, result.Price);
        Assert.Equal("Test Category", result.CategoryName);
    }

    [Fact]
    public async Task GetProductByIdAsync_NonExistingProduct_ReturnsNull()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Products.GetProductWithCategoryAsync(999))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _service.GetProductByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateProductAsync_ValidProduct_ReturnsCreatedProductDto()
    {
        // Arrange
        var createDto = new CreateProductDto
        {
            Name = "New Product",
            Description = "New Description",
            Price = 49.99m,
            Stock = 20,
            CategoryId = 1
        };

        var addedProduct = new Product
        {
            Id = 1,
            Name = createDto.Name,
            Description = createDto.Description,
            Price = createDto.Price,
            Stock = createDto.Stock,
            CategoryId = createDto.CategoryId,
            Category = new Category { Id = 1, Name = "Test Category" }
        };

        _unitOfWorkMock.Setup(u => u.Products.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync(addedProduct);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync())
            .ReturnsAsync(1);
        _unitOfWorkMock.Setup(u => u.Products.GetProductWithCategoryAsync(It.IsAny<int>()))
            .ReturnsAsync(addedProduct);

        // Act
        var result = await _service.CreateProductAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Product", result.Name);
        Assert.Equal(49.99m, result.Price);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_ExistingProduct_ReturnsTrue()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Test" };
        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(1)).ReturnsAsync(product);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _service.DeleteProductAsync(1);

        // Assert
        Assert.True(result);
        _unitOfWorkMock.Verify(u => u.Products.Remove(product), Times.Once);
    }

    [Fact]
    public async Task DeleteProductAsync_NonExistingProduct_ReturnsFalse()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Products.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        // Act
        var result = await _service.DeleteProductAsync(999);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetProductsAsync_ReturnsPagedResult()
    {
        // Arrange
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Product 1", Description = "Desc 1", Price = 10, Stock = 5, CategoryId = 1, Category = new Category { Id = 1, Name = "Cat 1" } },
            new() { Id = 2, Name = "Product 2", Description = "Desc 2", Price = 20, Stock = 10, CategoryId = 1, Category = new Category { Id = 1, Name = "Cat 1" } }
        };

        _unitOfWorkMock.Setup(u => u.Products.GetPagedProductsAsync(1, 10, null, null, null, null, null, false))
            .ReturnsAsync((products.AsEnumerable(), 2));

        // Act
        var result = await _service.GetProductsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.Items.Count());
    }
}
