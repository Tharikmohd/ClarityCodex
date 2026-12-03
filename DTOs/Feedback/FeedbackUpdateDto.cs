using Claritycodex.Enums;

namespace Claritycodex.DTOs.Feedback
{
    public class FeedbackUpdateDto
    {
        public FeedbackStatus Status { get; set; }
        public string? AdminReply { get; set; }
    }
}
