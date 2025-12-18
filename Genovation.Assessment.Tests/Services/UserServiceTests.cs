using FluentAssertions;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Services;
using Genovation.Assessment.Infrastructure.Entities;
using Genovation.Assessment.Infrastructure.Repositories;
using Moq;
using System.Security.Cryptography;
using System.Text;

namespace Genovation.Assessment.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IGenericRepository<User>> _mockRepo;
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _mockRepo = new Mock<IGenericRepository<User>>();
        _sut = new UserService(_mockRepo.Object);
    }

    #region Helper Methods

    private static (byte[] hash, byte[] salt) CreatePasswordHash(string password)
    {
        using var hmac = new HMACSHA512();
        var salt = hmac.Key;
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return (hash, salt);
    }

    #endregion

    #region RegisterAsync Tests

    [Fact]
    public async Task RegisterAsync_WithValidData_ReturnsSuccess()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var (success, error) = await _sut.RegisterAsync("newuser", "new@email.com", "Password123!");

        // Assert
        success.Should().BeTrue();
        error.Should().BeNull();
        _mockRepo.Verify(r => r.AddAsync(It.Is<User>(u => 
            u.Username == "newuser" && 
            u.Email == "new@email.com" && 
            u.Role == "User")), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithAdminRole_CreatesAdminUser()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<User>())).Returns(Task.CompletedTask);
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var (success, error) = await _sut.RegisterAsync("adminuser", "admin@email.com", "Password123!", "Admin");

        // Assert
        success.Should().BeTrue();
        _mockRepo.Verify(r => r.AddAsync(It.Is<User>(u => u.Role == "Admin")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateUsername_ReturnsError()
    {
        // Arrange
        var existingUsers = new List<User>
        {
            new() { Username = "existinguser", Email = "existing@email.com" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(existingUsers);

        // Act
        var (success, error) = await _sut.RegisterAsync("existinguser", "new@email.com", "Password123!");

        // Assert
        success.Should().BeFalse();
        error.Should().Be("Username already exists.");
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateUsername_CaseInsensitive_ReturnsError()
    {
        // Arrange
        var existingUsers = new List<User>
        {
            new() { Username = "ExistingUser", Email = "existing@email.com" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(existingUsers);

        // Act
        var (success, error) = await _sut.RegisterAsync("existinguser", "new@email.com", "Password123!");

        // Assert
        success.Should().BeFalse();
        error.Should().Be("Username already exists.");
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ReturnsError()
    {
        // Arrange
        var existingUsers = new List<User>
        {
            new() { Username = "existinguser", Email = "existing@email.com" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(existingUsers);

        // Act
        var (success, error) = await _sut.RegisterAsync("newuser", "existing@email.com", "Password123!");

        // Assert
        success.Should().BeFalse();
        error.Should().Be("Email already exists.");
    }

    #endregion

    #region AuthenticateAsync Tests

    [Fact]
    public async Task AuthenticateAsync_WithValidCredentials_ReturnsSuccessAndUser()
    {
        // Arrange
        var (hash, salt) = CreatePasswordHash("CorrectPassword");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@email.com",
            PasswordHash = hash,
            PasswordSalt = salt,
            Role = "User"
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { user });

        // Act
        var (success, returnedUser, error) = await _sut.AuthenticateAsync("testuser", "CorrectPassword");

        // Assert
        success.Should().BeTrue();
        returnedUser.Should().NotBeNull();
        returnedUser!.Username.Should().Be("testuser");
        error.Should().BeNull();
    }

    [Fact]
    public async Task AuthenticateAsync_WithInvalidUsername_ReturnsFailure()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());

        // Act
        var (success, user, error) = await _sut.AuthenticateAsync("nonexistent", "password");

        // Assert
        success.Should().BeFalse();
        user.Should().BeNull();
        error.Should().Be("Invalid username or password.");
    }

    [Fact]
    public async Task AuthenticateAsync_WithInvalidPassword_ReturnsFailure()
    {
        // Arrange
        var (hash, salt) = CreatePasswordHash("CorrectPassword");
        var user = new User
        {
            Username = "testuser",
            PasswordHash = hash,
            PasswordSalt = salt
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { user });

        // Act
        var (success, returnedUser, error) = await _sut.AuthenticateAsync("testuser", "WrongPassword");

        // Assert
        success.Should().BeFalse();
        returnedUser.Should().BeNull();
        error.Should().Be("Invalid username or password.");
    }

    [Fact]
    public async Task AuthenticateAsync_WithCaseInsensitiveUsername_ReturnsSuccess()
    {
        // Arrange
        var (hash, salt) = CreatePasswordHash("Password123");
        var user = new User
        {
            Username = "TestUser",
            PasswordHash = hash,
            PasswordSalt = salt
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { user });

        // Act
        var (success, _, _) = await _sut.AuthenticateAsync("testuser", "Password123");

        // Assert
        success.Should().BeTrue();
    }

    #endregion

    #region GetByUsernameAsync Tests

    [Fact]
    public async Task GetByUsernameAsync_WhenUserExists_ReturnsUser()
    {
        // Arrange
        var user = new User { Username = "testuser", Email = "test@email.com" };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { user });

        // Act
        var result = await _sut.GetByUsernameAsync("testuser");

        // Assert
        result.Should().NotBeNull();
        result!.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task GetByUsernameAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());

        // Act
        var result = await _sut.GetByUsernameAsync("nonexistent");

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsersAsDtos()
    {
        // Arrange
        var users = new List<User>
        {
            new() { Id = Guid.NewGuid(), Username = "user1", Email = "user1@email.com", Role = "User" },
            new() { Id = Guid.NewGuid(), Username = "user2", Email = "user2@email.com", Role = "Admin" }
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(u => u.Username == "user1" && u.Role == "User");
        result.Should().Contain(u => u.Username == "user2" && u.Role == "Admin");
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WhenUserExists_ReturnsUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "testuser", Email = "test@email.com", Role = "User" };
        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _sut.GetByIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(userId);
        result.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync((User?)null);

        // Act
        var result = await _sut.GetByIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WhenUserExists_UpdatesAndReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new User { Id = userId, Username = "oldname", Email = "old@email.com", Role = "User" };
        var updateDto = new UpdateUserDto("newname", "new@email.com", "Admin");

        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync(existingUser);
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { existingUser });
        _mockRepo.Setup(r => r.Update(It.IsAny<User>()));
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.UpdateAsync(userId, updateDto);

        // Assert
        result.Should().BeTrue();
        existingUser.Username.Should().Be("newname");
        existingUser.Email.Should().Be("new@email.com");
        existingUser.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task UpdateAsync_WhenUserDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync((User?)null);

        // Act
        var result = await _sut.UpdateAsync(userId, new UpdateUserDto("name", "email", null));

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateUsername_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existingUser = new User { Id = userId, Username = "user1", Email = "user1@email.com" };
        var otherUser = new User { Id = Guid.NewGuid(), Username = "user2", Email = "user2@email.com" };

        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync(existingUser);
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { existingUser, otherUser });

        // Act
        var result = await _sut.UpdateAsync(userId, new UpdateUserDto("user2", "user1@email.com", null));

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WhenUserExists_DeletesAndReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "todelete" };

        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync(user);
        _mockRepo.Setup(r => r.Remove(user));
        _mockRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.DeleteAsync(userId);

        // Assert
        result.Should().BeTrue();
        _mockRepo.Verify(r => r.Remove(user), Times.Once);
        _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenUserDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetAsync(userId)).ReturnsAsync((User?)null);

        // Act
        var result = await _sut.DeleteAsync(userId);

        // Assert
        result.Should().BeFalse();
        _mockRepo.Verify(r => r.Remove(It.IsAny<User>()), Times.Never);
    }

    #endregion
}

