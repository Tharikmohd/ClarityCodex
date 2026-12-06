using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;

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
    }
}