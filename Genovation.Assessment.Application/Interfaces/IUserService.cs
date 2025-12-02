using System.Threading.Tasks;
using Genovation.Assessment.Infrastructure.Entities;

namespace Genovation.Assessment.Application.Interfaces
{
    public interface IUserService
    {
        Task<(bool Success, string? Error)> RegisterAsync(string username, string email, string password, string role = "User");
        Task<(bool Success, User? User, string? Error)> AuthenticateAsync(string username, string password);
        Task<User?> GetByUsernameAsync(string username);
    }
}
