using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class AnnouncementRepository : IAnnouncementRepository
    {
        private readonly AppDbContext appdb;

        public AnnouncementRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }

        public async Task AddAsync(Announcement announcement)
        {
            await appdb.announcements.AddAsync(announcement);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<Announcement>> GetAllAsync()
        {
            return await appdb.announcements
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<Announcement?> GetByIdAsync(int id)
        {
            return await appdb.announcements
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task UpdateAsync(Announcement announcement)
        {
            appdb.announcements.Update(announcement);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteAsync(Announcement announcement)
        {
            appdb.announcements.Remove(announcement);
            await appdb.SaveChangesAsync();
        }
    }
}