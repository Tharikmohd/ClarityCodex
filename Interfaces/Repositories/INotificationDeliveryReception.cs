using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface INotificationDeliveryRepository
    {
        Task AddAsync(NotificationDelivery delivery);

        Task UpdateAsync(NotificationDelivery delivery);
    }
}