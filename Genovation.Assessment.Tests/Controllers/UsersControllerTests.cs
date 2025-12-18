using FluentAssertions;
using Genovation.Assessment.Api.Controllers;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace Genovation.Assessment.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _mockService;
    private readonly UsersController _sut;

    public UsersControllerTests()
    {
        _mockService = new Mock<IUserService>();
        _sut = new UsersController(_mockService.Object);
    }

    #region Helper Methods

    private void SetupUserContext(string userId, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new("sub", userId),
            new(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = claimsPrincipal }
        };
    }

    #endregion

    #region GetAll Tests

    [Fact]
    public async Task GetAll_ReturnsOkWithUsers()
    {
        // Arrange
        var users = new List<UserDto>
        {
            new(Guid.NewGuid(), "user1", "user1@email.com", "User", DateTime.UtcNow),
            new(Guid.NewGuid(), "user2", "user2@email.com", "Admin", DateTime.UtcNow)
        };
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(users);

        // Act
        var result = await _sut.GetAll();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUsers = okResult.Value.Should().BeAssignableTo<IEnumerable<UserDto>>().Subject;
        returnedUsers.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_WhenNoUsers_ReturnsOkWithEmptyList()
    {
        // Arrange
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<UserDto>());

        // Act
        var result = await _sut.GetAll();

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUsers = okResult.Value.Should().BeAssignableTo<IEnumerable<UserDto>>().Subject;
        returnedUsers.Should().BeEmpty();
    }

    #endregion

    #region Get Tests

    [Fact]
    public async Task Get_AsAdmin_WhenUserExists_ReturnsOkWithUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new UserDto(userId, "testuser", "test@email.com", "User", DateTime.UtcNow);
        SetupUserContext(Guid.NewGuid().ToString(), "Admin"); // Admin viewing another user
        _mockService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _sut.Get(userId);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUser = okResult.Value.Should().BeOfType<UserDto>().Subject;
        returnedUser.Id.Should().Be(userId);
    }

    [Fact]
    public async Task Get_AsUser_ViewingOwnProfile_ReturnsOkWithUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new UserDto(userId, "testuser", "test@email.com", "User", DateTime.UtcNow);
        SetupUserContext(userId.ToString(), "User"); // User viewing own profile
        _mockService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        var result = await _sut.Get(userId);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedUser = okResult.Value.Should().BeOfType<UserDto>().Subject;
        returnedUser.Id.Should().Be(userId);
    }

    [Fact]
    public async Task Get_AsUser_ViewingOtherProfile_ReturnsForbid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        SetupUserContext(currentUserId.ToString(), "User"); // User trying to view another user's profile

        // Act
        var result = await _sut.Get(userId);

        // Assert
        result.Should().BeOfType<ForbidResult>();
    }

    [Fact]
    public async Task Get_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        SetupUserContext(userId.ToString(), "Admin");
        _mockService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync((UserDto?)null);

        // Act
        var result = await _sut.Get(userId);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    #endregion

    #region Update Tests

    [Fact]
    public async Task Update_AsAdmin_WhenUserExists_ReturnsNoContent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateDto = new UpdateUserDto("newname", "new@email.com", "Admin");
        SetupUserContext(Guid.NewGuid().ToString(), "Admin");
        _mockService.Setup(s => s.UpdateAsync(userId, It.IsAny<UpdateUserDto>())).ReturnsAsync(true);

        // Act
        var result = await _sut.Update(userId, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Update_AsUser_UpdatingOwnProfile_ReturnsNoContent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateDto = new UpdateUserDto("newname", "new@email.com", null);
        SetupUserContext(userId.ToString(), "User");
        _mockService.Setup(s => s.UpdateAsync(userId, It.IsAny<UpdateUserDto>())).ReturnsAsync(true);

        // Act
        var result = await _sut.Update(userId, updateDto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Update_AsUser_UpdatingOtherProfile_ReturnsForbid()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();
        var updateDto = new UpdateUserDto("newname", "new@email.com", null);
        SetupUserContext(currentUserId.ToString(), "User");

        // Act
        var result = await _sut.Update(userId, updateDto);

        // Assert
        result.Should().BeOfType<ForbidResult>();
    }

    [Fact]
    public async Task Update_AsUser_TryingToChangeRole_RoleIsStripped()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateDto = new UpdateUserDto("newname", "new@email.com", "Admin"); // User trying to make themselves admin
        SetupUserContext(userId.ToString(), "User");
        _mockService.Setup(s => s.UpdateAsync(userId, It.IsAny<UpdateUserDto>())).ReturnsAsync(true);

        // Act
        await _sut.Update(userId, updateDto);

        // Assert - Verify the role was stripped (set to null)
        _mockService.Verify(s => s.UpdateAsync(userId, It.Is<UpdateUserDto>(dto => dto.Role == null)), Times.Once);
    }

    [Fact]
    public async Task Update_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var updateDto = new UpdateUserDto("name", "email@test.com", null);
        SetupUserContext(userId.ToString(), "Admin");
        _mockService.Setup(s => s.UpdateAsync(userId, It.IsAny<UpdateUserDto>())).ReturnsAsync(false);

        // Act
        var result = await _sut.Update(userId, updateDto);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    #endregion

    #region Delete Tests

    [Fact]
    public async Task Delete_WhenUserExists_ReturnsNoContent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(userId)).ReturnsAsync(true);

        // Act
        var result = await _sut.Delete(userId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(userId)).ReturnsAsync(false);

        // Act
        var result = await _sut.Delete(userId);

        // Assert
        result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task Delete_CallsServiceWithCorrectId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        // Act
        await _sut.Delete(userId);

        // Assert
        _mockService.Verify(s => s.DeleteAsync(userId), Times.Once);
    }

    #endregion
}

