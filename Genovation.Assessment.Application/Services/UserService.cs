using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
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
