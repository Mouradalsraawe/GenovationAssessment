using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Infrastructure.Entities;

namespace Genovation.Assessment.Application.Interfaces
{
    public interface IUserService
    {
        Task<(bool Success, string? Error)> RegisterAsync(string username, string email, string password, string role = "User");
        Task<(bool Success, User? User, string? Error)> AuthenticateAsync(string username, string password);
        Task<User?> GetByUsernameAsync(string username);
        
        // CRUD operations
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(Guid id);
        Task<bool> UpdateAsync(Guid id, UpdateUserDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
