using Claritycodex.Enums;

namespace Claritycodex.Models
{
    public class NotificationDelivery
    {
        public int Id { get; set; }

        public int NotificationId { get; set; }

        public NotificationChannel Channel { get; set; }

        public NotificationDeliveryStatus Status { get; set; } = NotificationDeliveryStatus.Pending;

        public string? ProviderMessageId { get; set; }

        public string? ErrorMessage { get; set; }

        public int AttemptCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SentAt { get; set; }

        public Notification? Notification { get; set; }
    }
}