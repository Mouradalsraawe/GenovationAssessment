using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Genovation.Assessment.Api.Exceptions;
using Genovation.Assessment.Api.Models;
using Genovation.Assessment.Application.Interfaces;
using Genovation.Assessment.Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Genovation.Assessment.Api.Controllers
{
    /// <summary>
    /// Authentication Controller
    /// - Register: Public (creates User role by default)
    /// - Register Admin: Admin only (can create Admin users)
    /// - Login: Public
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        public AuthController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        /// <summary>
        /// Register a new user - Public endpoint (always creates User role)
        /// </summary>
        /// <param name="dto">Registration data</param>
        /// <response code="201">User registered successfully</response>
        /// <response code="400">Invalid registration data or user already exists</response>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            // Validate input
            ValidateRegistration(dto);

            // Public registration always creates User role for security
            var (success, error) = await _userService.RegisterAsync(dto.Username, dto.Email, dto.Password, "User");
            if (!success)
            {
                throw new ConflictException(error ?? "Registration failed");
            }
            
            return StatusCode(201, ApiResponse.SuccessResponse("User registered successfully. Please login."));
        }

        /// <summary>
        /// Register a new admin user - Admin only
        /// </summary>
        /// <param name="dto">Registration data with role</param>
        /// <response code="201">User registered successfully</response>
        /// <response code="400">Invalid registration data</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPost("register-admin")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RegisterAdmin(RegisterDto dto)
        {
            // Validate input
            ValidateRegistration(dto);

            // Only existing admins can create new admin users
            var role = dto.Role ?? "Admin";
            if (role != "Admin" && role != "User")
            {
                throw new BadRequestException("Invalid role. Must be 'Admin' or 'User'.");
            }
            
            var (success, error) = await _userService.RegisterAsync(dto.Username, dto.Email, dto.Password, role);
            if (!success)
            {
                throw new ConflictException(error ?? "Registration failed");
            }
            
            return StatusCode(201, ApiResponse.SuccessResponse($"{role} registered successfully"));
        }

        /// <summary>
        /// Login - Public endpoint
        /// </summary>
        /// <param name="dto">Login credentials</param>
        /// <returns>JWT token and user info</returns>
        /// <response code="200">Login successful</response>
        /// <response code="401">Invalid credentials</response>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                throw new BadRequestException("Username is required");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new BadRequestException("Password is required");
            }

            var (success, user, error) = await _userService.AuthenticateAsync(dto.Username, dto.Password);
            if (!success || user == null)
            {
                throw new UnauthorizedException(error ?? "Invalid username or password");
            }

            var token = GenerateJwtToken(user);
            var response = new LoginResponseDto(token, user.Role, user.Username, user.Id.ToString());
            
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(response, "Login successful"));
        }

        private void ValidateRegistration(RegisterDto dto)
        {
            var errors = new Dictionary<string, string[]>();

            if (string.IsNullOrWhiteSpace(dto.Username))
            {
                errors.Add("username", new[] { "Username is required" });
            }
            else if (dto.Username.Length < 3)
            {
                errors.Add("username", new[] { "Username must be at least 3 characters" });
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                errors.Add("email", new[] { "Email is required" });
            }
            else if (!IsValidEmail(dto.Email))
            {
                errors.Add("email", new[] { "Invalid email format" });
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                errors.Add("password", new[] { "Password is required" });
            }
            else if (dto.Password.Length < 6)
            {
                errors.Add("password", new[] { "Password must be at least 6 characters" });
            }

            if (errors.Count > 0)
            {
                throw new BadRequestException("Validation failed", errors);
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim("username", user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpiresMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // DTOs
    public record RegisterDto(string Username, string Email, string Password, string? Role);
    public record LoginDto(string Username, string Password);
    public record LoginResponseDto(string Token, string Role, string Username, string UserId);
}
