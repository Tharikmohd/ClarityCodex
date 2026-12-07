using Claritycodex.DTOs.Notification;

namespace Claritycodex.Interfaces.Services
{
    public interface INotificationService
    {
        Task CreateAsync(int userId,string title,string message, string type,string? whatsappTemplateName = null,
                            string? whatsappLanguageCode = null,string[]? whatsappParameters = null, string? idempotencyKey = null);

        Task<List<NotificationResponseDto>> GetMyNotificationsAsync(int userId);

        Task<int> GetUnreadCountAsync(int userId);

        Task<bool> MarkAsReadAsync(int id, int userId);

        Task MarkAllAsReadAsync(int userId);
        Task ProcessPendingRetriesAsync();
    }
}