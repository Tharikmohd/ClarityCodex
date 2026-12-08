using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<bool> usernameexistsAsync(string username);
        Task<bool> emailexistsAsync(string email);
        Task<User?> GetbyEmailAsync(string email);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task<User?> GetByIdAsync(int userId);
        Task<User?> GetByIdWithContactAsync(int userId);
    }
}