using Claritycodex.Enums;
using System.ComponentModel.DataAnnotations;

namespace Claritycodex.Models
{
    public class NotificationDelivery
    {
        public int Id { get; set; }

        public int NotificationId { get; set; }

        public NotificationChannel Channel { get; set; }

        [MaxLength(256)]
        public string? RecipientAddress { get; set; }

        [MaxLength(100)]
        public string? TemplateName { get; set; }

        [MaxLength(20)]
        public string? LanguageCode { get; set; }

        [MaxLength(2000)]
        public string? TemplateParametersJson { get; set; }

        public NotificationDeliveryStatus Status { get; set; } = NotificationDeliveryStatus.Pending;

        public string? ProviderMessageId { get; set; }

        public string? ErrorMessage { get; set; }

        public int AttemptCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? SentAt { get; set; }

        public Notification? Notification { get; set; }
        public DateTime? LastAttemptAt { get; set; }

        public DateTime? NextRetryAt { get; set; }
    }
}