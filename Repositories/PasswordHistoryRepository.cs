using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class PasswordHistoryRepository : IPasswordHistoryRepository
    {
        private readonly AppDbContext dbcontext;

        public PasswordHistoryRepository(AppDbContext context)
        {
            dbcontext = context;
        }

        public async Task AddAsync(PasswordHistory history)
        {
            await dbcontext.passwordHistories.AddAsync(history);
            await dbcontext.SaveChangesAsync();
        }

        public async Task<List<PasswordHistory>> GetRecentPasswordsAsync(
            int userId, int count)
        {
            return await dbcontext.passwordHistories.Where(ph => ph.UserId == userId)
                    .OrderByDescending(ph => ph.CreatedAt).Take(count).ToListAsync();
        }

        public async Task DeleteOldPasswordsAsync(int userId, int keepCount)
        {
            var oldPasswords = await dbcontext.passwordHistories.Where(ph => ph.UserId == userId)
                         .OrderByDescending(ph => ph.CreatedAt).Skip(keepCount).ToListAsync();

            dbcontext.passwordHistories.RemoveRange(oldPasswords);

            await dbcontext.SaveChangesAsync();
        }
    }
}