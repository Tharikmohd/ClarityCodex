using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class ParentRepository : IParentRepository
    {
        private readonly AppDbContext appdb;
        public ParentRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(Parent parent)
        {
            await appdb.parent.AddAsync(parent);
            await appdb.SaveChangesAsync();
        }

        public async Task<Parent?> GetbyParentcodeAsync(string parentcode)
        {
            return await appdb.parent
                 .Include(p => p.User)
                 .Include(p => p.ParentStudents)
                     .ThenInclude(ps => ps.Student)
                 .FirstOrDefaultAsync(p => p.ParentCode == parentcode);
        }

        public async Task<Parent?> GetUserIdAsync(int userid)
        {
            return await appdb.parent.Include(p => p.User).Include(p => p.ParentStudents)
                    .ThenInclude(ps => ps.Student).FirstOrDefaultAsync(p => p.UserId == userid);
        }

        public async Task UpdateAsync(Parent parent)
        {
             appdb.parent.Update(parent);
            await appdb.SaveChangesAsync();

        }

        public async Task<Parent?> GetParentWithUserAsync(string parentcode)
        {
            return await appdb.parent
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.ParentCode == parentcode);
        }

        public async Task<bool> DeleteParentAsync(string parentcode)
        {
            var parent = await appdb.parent
                .Include(p => p.User)
                .Include(p => p.ParentStudents)
                .FirstOrDefaultAsync(p => p.ParentCode == parentcode);

            if (parent == null)
                return false;

            // Prevent deletion if students are linked
            if (parent.ParentStudents.Any())
                return false;

            // Delete parent profile
            appdb.parent.Remove(parent);

            // Delete associated login account
            appdb.user.Remove(parent.User);

            await appdb.SaveChangesAsync();

            return true;
        }

        public async Task<List<Parent>> GetParentAsync()
        {
            return await appdb.parent
                .Include(p => p.User)
                .Include(p => p.ParentStudents)
                    .ThenInclude(ps => ps.Student)
                .ToListAsync();
        }
    }
}
