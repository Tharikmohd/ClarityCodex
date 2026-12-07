using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface INotificationDeliveryRepository
    {
        Task AddAsync(NotificationDelivery delivery);

        Task UpdateAsync(NotificationDelivery delivery);

        Task<List<NotificationDelivery>> GetPendingRetriesAsync(DateTime currentTime,int maxAttempts);
    }
}