using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Genovation.Assessment.Infrastructure.Entities;
using Genovation.Assessment.Infrastructure.Repositories;

namespace Genovation.Assessment.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepo;
        public UserService(IGenericRepository<User> userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<(bool Success, string? Error)> RegisterAsync(string username, string email, string password, string role = "User")
        {
            var all = (await _userRepo.GetAllAsync()).ToList();
            if (all.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                return (false, "Username already exists.");
            if (all.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return (false, "Email already exists.");

            CreatePasswordHash(password, out var hash, out var salt);
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = role
            };
            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, User? User, string? Error)> AuthenticateAsync(string username, string password)
        {
            var all = await _userRepo.GetAllAsync();
            var user = all.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return (false, null, "Invalid username or password.");

            if (!VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt))
                return (false, null, "Invalid username or password.");

            return (true, user, null);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var all = await _userRepo.GetAllAsync();
            return all.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        // CRUD operations
        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepo.GetAllAsync();
            return users.Select(u => new UserDto(u.Id, u.Username, u.Email, u.Role, u.CreatedAt));
        }

        public async Task<UserDto?> GetByIdAsync(Guid id)
        {
            var user = await _userRepo.GetAsync(id);
            return user == null ? null : new UserDto(user.Id, user.Username, user.Email, user.Role, user.CreatedAt);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateUserDto dto)
        {
            var user = await _userRepo.GetAsync(id);
            if (user == null) return false;

            // Check for duplicate username/email (excluding current user)
            var all = (await _userRepo.GetAllAsync()).ToList();
            if (all.Any(u => u.Id != id && u.Username.Equals(dto.Username, StringComparison.OrdinalIgnoreCase)))
                return false;
            if (all.Any(u => u.Id != id && u.Email.Equals(dto.Email, StringComparison.OrdinalIgnoreCase)))
                return false;

            user.Username = dto.Username;
            user.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.Role))
                user.Role = dto.Role;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await _userRepo.GetAsync(id);
            if (user == null) return false;

            _userRepo.Remove(user);
            await _userRepo.SaveChangesAsync();
            return true;
        }

        private static void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
        {
            using var hmac = new HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA512(storedSalt);
            var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computed.SequenceEqual(storedHash);
        }
    }
}
