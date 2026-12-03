using Claritycodex.Enums;

namespace Claritycodex.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        // Parent who submitted the feedback
        public int ParentId { get; set; }
        public Parent Parent { get; set; } = null!;

        // Null for parent feedback; populated for student feedback
        public int? StudentId { get; set; }
        public Student? Student { get; set; }

        public string Message { get; set; } = string.Empty;

        public FeedbackStatus Status { get; set; } = FeedbackStatus.Pending;

        // Admin/Staff response
        public string? AdminReply { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RepliedAt { get; set; }
    }
}