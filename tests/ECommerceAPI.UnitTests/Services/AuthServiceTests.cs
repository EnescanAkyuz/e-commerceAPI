using ECommerceAPI.Application.Services;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Enums;
using ECommerceAPI.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Moq;

namespace ECommerceAPI.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly IConfiguration _configuration;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        var configValues = new Dictionary<string, string?>
        {
            { "Jwt:Secret", "ECommerceAPI-Super-Secret-Key-That-Is-At-Least-256-Bits-Long-2024!" },
            { "Jwt:Issuer", "ECommerceAPI" },
            { "Jwt:Audience", "ECommerceAPI-Client" }
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configValues)
            .Build();

        _service = new AuthService(_unitOfWorkMock.Object, _configuration);
    }

    [Fact]
    public async Task RegisterAsync_NewUser_ReturnsAuthResponse()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Users.EmailExistsAsync("test@test.com")).ReturnsAsync(false);
        _unitOfWorkMock.Setup(u => u.Users.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 1; return u; });
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        // Act
        var result = await _service.RegisterAsync(new Application.DTOs.Auth.RegisterDto
        {
            Email = "test@test.com",
            Password = "Test123!",
            FullName = "Test User"
        });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("test@test.com", result.Email);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ThrowsException()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Users.EmailExistsAsync("existing@test.com")).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.RegisterAsync(new Application.DTOs.Auth.RegisterDto
            {
                Email = "existing@test.com",
                Password = "Test123!",
                FullName = "Test User"
            }));
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Email = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Test123!"),
            FullName = "Test User",
            Role = UserRole.Customer
        };

        _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync("test@test.com")).ReturnsAsync(user);

        // Act
        var result = await _service.LoginAsync(new Application.DTOs.Auth.LoginDto
        {
            Email = "test@test.com",
            Password = "Test123!"
        });

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("test@test.com", result.Email);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorized()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Email = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword"),
            FullName = "Test User"
        };

        _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync("test@test.com")).ReturnsAsync(user);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.LoginAsync(new Application.DTOs.Auth.LoginDto
            {
                Email = "test@test.com",
                Password = "WrongPassword"
            }));
    }

    [Fact]
    public async Task LoginAsync_NonExistentUser_ThrowsUnauthorized()
    {
        // Arrange
        _unitOfWorkMock.Setup(u => u.Users.GetByEmailAsync("none@test.com")).ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.LoginAsync(new Application.DTOs.Auth.LoginDto
            {
                Email = "none@test.com",
                Password = "Test123!"
            }));
    }
}
