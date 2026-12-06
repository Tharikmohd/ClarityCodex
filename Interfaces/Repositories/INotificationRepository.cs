using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);

        Task<List<Notification>> GetByUserIdAsync(int userId);

        Task<Notification?> GetByIdAsync(int id, int userId);

        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAsReadAsync(int id, int userId);

        Task MarkAllAsReadAsync(int userId);
        Task<bool> ExistsByIdempotencyKeyAsync(int userId, string idempotencyKey);
    }
}