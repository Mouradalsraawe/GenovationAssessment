using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Genovation.Assessment.Api.Exceptions;
using Genovation.Assessment.Api.Models;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Genovation.Assessment.Api.Controllers
{
    /// <summary>
    /// Users API Controller
    /// Role-Based Access:
    /// - GET (all users): Admin only
    /// - GET (single user): Admin can view any, User can only view own profile
    /// - PUT (update): Admin can update any, User can only update own profile
    /// - DELETE: Admin only
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Get all users - Admin only
        /// </summary>
        /// <returns>List of all users</returns>
        /// <response code="200">Returns the list of users</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<UserDto>>.SuccessResponse(users, "Users retrieved successfully"));
        }

        /// <summary>
        /// Get user by ID - Admin can view any user, User can only view own profile
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        /// <response code="200">Returns the user</response>
        /// <response code="403">Forbidden - Cannot access other user's profile</response>
        /// <response code="404">User not found</response>
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,User")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(Guid id)
        {
            // Users can only view their own profile, Admins can view any
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                             ?? User.FindFirst("sub")?.Value;
            var isAdmin = User.IsInRole("Admin");
            
            if (!isAdmin && currentUserId != id.ToString())
            {
                throw new ForbiddenException("You can only view your own profile");
            }

            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                throw new NotFoundException("User", id);
            }
            return Ok(ApiResponse<UserDto>.SuccessResponse(user, "User retrieved successfully"));
        }

        /// <summary>
        /// Update user - Admin can update any user, User can only update own profile
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="dto">User update data</param>
        /// <response code="200">User updated successfully</response>
        /// <response code="400">Invalid user data</response>
        /// <response code="403">Forbidden - Cannot update other user's profile</response>
        /// <response code="404">User not found</response>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin,User")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateUserDto dto)
        {
            // Users can only update their own profile, Admins can update any
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                             ?? User.FindFirst("sub")?.Value;
            var isAdmin = User.IsInRole("Admin");
            
            if (!isAdmin && currentUserId != id.ToString())
            {
                throw new ForbiddenException("You can only update your own profile");
            }

            // Validate input
            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                throw new BadRequestException("Username is required");
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new BadRequestException("Email is required");
            }

            // Non-admin users cannot change their role
            if (!isAdmin && !string.IsNullOrEmpty(dto.Role))
            {
                dto = dto with { Role = null };
            }

            var success = await _userService.UpdateAsync(id, dto);
            if (!success)
            {
                throw new NotFoundException("User", id);
            }
            return Ok(ApiResponse.SuccessResponse("User updated successfully"));
        }

        /// <summary>
        /// Delete user - Admin only
        /// </summary>
        /// <param name="id">User ID</param>
        /// <response code="200">User deleted successfully</response>
        /// <response code="403">Forbidden - Admin role required</response>
        /// <response code="404">User not found</response>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Prevent admin from deleting themselves
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                             ?? User.FindFirst("sub")?.Value;
            
            if (currentUserId == id.ToString())
            {
                throw new BadRequestException("You cannot delete your own account");
            }

            var success = await _userService.DeleteAsync(id);
            if (!success)
            {
                throw new NotFoundException("User", id);
            }
            return Ok(ApiResponse.SuccessResponse("User deleted successfully"));
        }
    }
}
