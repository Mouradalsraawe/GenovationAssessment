using FluentAssertions;
using Genovation.Assessment.Api.Controllers;
using Genovation.Assessment.Application.Interfaces;
using Genovation.Assessment.Infrastructure.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Security.Claims;

namespace Genovation.Assessment.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _mockUserService;
    private readonly Mock<IConfiguration> _mockConfig;
    private readonly AuthController _sut;

    public AuthControllerTests()
    {
        _mockUserService = new Mock<IUserService>();
        _mockConfig = new Mock<IConfiguration>();
        
        // Setup JWT configuration
        var jwtSection = new Mock<IConfigurationSection>();
        jwtSection.Setup(s => s["Key"]).Returns("super-secret-key-for-testing-must-be-long-enough-256-bits");
        jwtSection.Setup(s => s["Issuer"]).Returns("TestIssuer");
        jwtSection.Setup(s => s["Audience"]).Returns("TestAudience");
        jwtSection.Setup(s => s["ExpiresMinutes"]).Returns("60");
        _mockConfig.Setup(c => c.GetSection("Jwt")).Returns(jwtSection.Object);
        
        _sut = new AuthController(_mockUserService.Object, _mockConfig.Object);
    }

    #region Helper Methods

    private void SetupAdminContext()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    #endregion

    #region Register Tests

    [Fact]
    public async Task Register_WithValidData_ReturnsOk()
    {
        // Arrange
        var registerDto = new RegisterDto("newuser", "new@email.com", "Password123!", null);
        _mockUserService.Setup(s => s.RegisterAsync("newuser", "new@email.com", "Password123!", "User"))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _sut.Register(registerDto);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(new { message = "User registered successfully" });
    }

    [Fact]
    public async Task Register_AlwaysCreatesUserRole_RegardlessOfInput()
    {
        // Arrange - Even if Role is specified, public registration should create "User" role
        var registerDto = new RegisterDto("newuser", "new@email.com", "Password123!", "Admin");
        _mockUserService.Setup(s => s.RegisterAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), "User"))
            .ReturnsAsync((true, (string?)null));

        // Act
        await _sut.Register(registerDto);

        // Assert - Verify it was called with "User" role, not "Admin"
        _mockUserService.Verify(s => s.RegisterAsync("newuser", "new@email.com", "Password123!", "User"), Times.Once);
    }

    [Fact]
    public async Task Register_WithDuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        var registerDto = new RegisterDto("existinguser", "new@email.com", "Password123!", null);
        _mockUserService.Setup(s => s.RegisterAsync("existinguser", "new@email.com", "Password123!", "User"))
            .ReturnsAsync((false, "Username already exists."));

        // Act
        var result = await _sut.Register(registerDto);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(new { error = "Username already exists." });
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        // Arrange
        var registerDto = new RegisterDto("newuser", "existing@email.com", "Password123!", null);
        _mockUserService.Setup(s => s.RegisterAsync("newuser", "existing@email.com", "Password123!", "User"))
            .ReturnsAsync((false, "Email already exists."));

        // Act
        var result = await _sut.Register(registerDto);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(new { error = "Email already exists." });
    }

    #endregion

    #region RegisterAdmin Tests

    [Fact]
    public async Task RegisterAdmin_WithValidData_ReturnsOk()
    {
        // Arrange
        SetupAdminContext();
        var registerDto = new RegisterDto("newadmin", "admin@email.com", "Password123!", "Admin");
        _mockUserService.Setup(s => s.RegisterAsync("newadmin", "admin@email.com", "Password123!", "Admin"))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _sut.RegisterAdmin(registerDto);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(new { message = "Admin registered successfully" });
    }

    [Fact]
    public async Task RegisterAdmin_WithUserRole_ReturnsOk()
    {
        // Arrange
        SetupAdminContext();
        var registerDto = new RegisterDto("newuser", "user@email.com", "Password123!", "User");
        _mockUserService.Setup(s => s.RegisterAsync("newuser", "user@email.com", "Password123!", "User"))
            .ReturnsAsync((true, (string?)null));

        // Act
        var result = await _sut.RegisterAdmin(registerDto);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(new { message = "User registered successfully" });
    }

    [Fact]
    public async Task RegisterAdmin_WithInvalidRole_ReturnsBadRequest()
    {
        // Arrange
        SetupAdminContext();
        var registerDto = new RegisterDto("newuser", "user@email.com", "Password123!", "InvalidRole");

        // Act
        var result = await _sut.RegisterAdmin(registerDto);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(new { error = "Invalid role. Must be 'Admin' or 'User'." });
    }

    [Fact]
    public async Task RegisterAdmin_WithNullRole_DefaultsToAdmin()
    {
        // Arrange
        SetupAdminContext();
        var registerDto = new RegisterDto("newadmin", "admin@email.com", "Password123!", null);
        _mockUserService.Setup(s => s.RegisterAsync("newadmin", "admin@email.com", "Password123!", "Admin"))
            .ReturnsAsync((true, (string?)null));

        // Act
        await _sut.RegisterAdmin(registerDto);

        // Assert
        _mockUserService.Verify(s => s.RegisterAsync("newadmin", "admin@email.com", "Password123!", "Admin"), Times.Once);
    }

    [Fact]
    public async Task RegisterAdmin_WhenServiceFails_ReturnsBadRequest()
    {
        // Arrange
        SetupAdminContext();
        var registerDto = new RegisterDto("existinguser", "existing@email.com", "Password123!", "Admin");
        _mockUserService.Setup(s => s.RegisterAsync("existinguser", "existing@email.com", "Password123!", "Admin"))
            .ReturnsAsync((false, "Username already exists."));

        // Act
        var result = await _sut.RegisterAdmin(registerDto);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().BeEquivalentTo(new { error = "Username already exists." });
    }

    #endregion

    #region Login Tests

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var loginDto = new LoginDto("testuser", "Password123!");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@email.com",
            Role = "User"
        };
        _mockUserService.Setup(s => s.AuthenticateAsync("testuser", "Password123!"))
            .ReturnsAsync((true, user, (string?)null));

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value;
        response.Should().NotBeNull();
        
        // Check that token, role, and username are in response
        var responseType = response!.GetType();
        responseType.GetProperty("token").Should().NotBeNull();
        responseType.GetProperty("role").Should().NotBeNull();
        responseType.GetProperty("username").Should().NotBeNull();
    }

    [Fact]
    public async Task Login_WithInvalidUsername_ReturnsUnauthorized()
    {
        // Arrange
        var loginDto = new LoginDto("nonexistent", "Password123!");
        _mockUserService.Setup(s => s.AuthenticateAsync("nonexistent", "Password123!"))
            .ReturnsAsync((false, (User?)null, "Invalid username or password."));

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorizedResult.Value.Should().BeEquivalentTo(new { error = "Invalid username or password." });
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        var loginDto = new LoginDto("testuser", "WrongPassword!");
        _mockUserService.Setup(s => s.AuthenticateAsync("testuser", "WrongPassword!"))
            .ReturnsAsync((false, (User?)null, "Invalid username or password."));

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
        unauthorizedResult.Value.Should().BeEquivalentTo(new { error = "Invalid username or password." });
    }

    [Fact]
    public async Task Login_ReturnsTokenWithCorrectUserInfo()
    {
        // Arrange
        var loginDto = new LoginDto("adminuser", "Password123!");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "adminuser",
            Email = "admin@email.com",
            Role = "Admin"
        };
        _mockUserService.Setup(s => s.AuthenticateAsync("adminuser", "Password123!"))
            .ReturnsAsync((true, user, (string?)null));

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value;
        
        // Verify role and username in response
        var responseDict = response!.GetType().GetProperties()
            .ToDictionary(p => p.Name, p => p.GetValue(response));
        
        responseDict["role"].Should().Be("Admin");
        responseDict["username"].Should().Be("adminuser");
    }

    #endregion
}

