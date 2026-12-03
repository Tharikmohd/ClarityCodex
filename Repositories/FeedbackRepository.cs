using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly AppDbContext appdb;
        public FeedbackRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(Feedback feedback)
        {
            await appdb.feedback.AddAsync(feedback);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteAsync(Feedback feedback)  
        {
             appdb.feedback.Remove(feedback);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<Feedback>> GetAllAsync()
        {
            return await appdb.feedback.Include(f => f.Student).Include(f => f.Parent)
                .OrderByDescending(a => a.CreatedAt).ToListAsync();
        }

        public async Task<Feedback?> GetByIdAsync(int id)
        {
            return await appdb.feedback.Include(f => f.Student).Include(f => f.Parent).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Feedback>> GetByParentIdAsync(int userid)
        {
            return await appdb.feedback.Include(f => f.Student).Include(f => f.Parent)
                .Where(f => f.Parent.UserId == userid).OrderByDescending(f => f.CreatedAt).ToListAsync();
        }


        public async Task UpdateAsync(Feedback feedback)
        {
            appdb.feedback.Update(feedback);
            await appdb.SaveChangesAsync();
        }
    }
}
