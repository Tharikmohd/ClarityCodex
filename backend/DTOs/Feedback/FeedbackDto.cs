using Claritycodex.Enums;

namespace Claritycodex.DTOs.Feedback
{
    public class FeedbackDto
    {
        public int Id { get; set; }

        public string ParentName { get; set; } = string.Empty;

        public string? StudentCode { get; set; }
        public string? StudentName { get; set; }

        public string Message { get; set; } = string.Empty;

        public FeedbackStatus Status { get; set; }

        public string? AdminReply { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? RepliedAt { get; set; }
    }
}