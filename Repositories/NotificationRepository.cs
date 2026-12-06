using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext dbcontext;

        public NotificationRepository(AppDbContext context)
        {
            dbcontext = context;
        }

        public async Task AddAsync(Notification notification)
        {
            await dbcontext.notifications.AddAsync(notification);
            await dbcontext.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetByUserIdAsync(int userId)
        {
            return await dbcontext.notifications.Where(n => n.UserId == userId)
                            .OrderByDescending(n => n.CreatedAt).ToListAsync();
        }

        public async Task<Notification?> GetByIdAsync(int id, int userId)
        {
            return await dbcontext.notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await dbcontext.notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<bool> MarkAsReadAsync(int id, int userId)
        {
            var notification = await GetByIdAsync(id, userId);

            if (notification == null)
                return false;

            notification.IsRead = true;

            await dbcontext.SaveChangesAsync();

            return true;
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            var notifications = await dbcontext.notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await dbcontext.SaveChangesAsync();
        }

        public async Task<bool> ExistsByIdempotencyKeyAsync(int userId, string idempotencyKey)
        {
            return await dbcontext.notifications.AnyAsync(n =>
                n.UserId == userId &&
                n.IdempotencyKey == idempotencyKey);
        }
    }
}