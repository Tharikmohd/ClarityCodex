using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IPasswordHistoryRepository
    {
        Task AddAsync(PasswordHistory history);

        Task<List<PasswordHistory>> GetRecentPasswordsAsync(int userId, int count);

        Task DeleteOldPasswordsAsync(int userId, int keepCount);
    }
}