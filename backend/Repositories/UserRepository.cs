using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Claritycodex.Models;

namespace Claritycodex.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext dbcontext;

        public UserRepository(AppDbContext appdb)
        {
            dbcontext = appdb;
        }
        public async Task<bool> usernameexistsAsync(string username)
        {
            return await dbcontext.user.AnyAsync(u => u.Username == username);
        }
        public async Task<bool> emailexistsAsync(string email)
        {
            return await dbcontext.user.AnyAsync(u => u.Email == email);
        }
        public async Task<User?> GetbyEmailAsync(string email)
        {
            return await dbcontext.user.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task AddAsync(User user)
        {
            await dbcontext.user.AddAsync(user);
            await dbcontext.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            dbcontext.user.Update(user);
            await dbcontext.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            return await dbcontext.user.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<User?> GetByIdWithContactAsync(int userId)
        {
            return await dbcontext.user.Include(u => u.Parent).Include(u => u.Staff)
                                    .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}