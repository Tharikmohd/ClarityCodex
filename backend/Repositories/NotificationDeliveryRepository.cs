using Claritycodex.Data;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class NotificationDeliveryRepository : INotificationDeliveryRepository
    {
        private readonly AppDbContext dbcontext;

        public NotificationDeliveryRepository(AppDbContext context)
        {
            dbcontext = context;
        }

        public async Task AddAsync(NotificationDelivery delivery)
        {
            await dbcontext.notificationDeliveries.AddAsync(delivery);
            await dbcontext.SaveChangesAsync();
        }

        public async Task UpdateAsync(NotificationDelivery delivery)
        {
            dbcontext.notificationDeliveries.Update(delivery);
            await dbcontext.SaveChangesAsync();
        }

        public async Task<List<NotificationDelivery>> GetPendingRetriesAsync(
            DateTime currentTime,
            int maxAttempts)
        {
            return await dbcontext.notificationDeliveries.Include(d => d.Notification)
                .Where(d =>
                    (d.Status == NotificationDeliveryStatus.Failed &&
                        d.NextRetryAt != null &&
                        d.NextRetryAt <= currentTime &&
                        d.AttemptCount < maxAttempts)).ToListAsync();
        }
    }
}