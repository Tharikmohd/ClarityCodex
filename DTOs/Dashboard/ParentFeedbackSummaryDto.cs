
using Claritycodex.DTOs.Feedback;

namespace Claritycodex.DTOs.Dashboard
{
    public class ParentFeedbackSummaryDto
    {
        public int TotalFeedback { get; set; }

        public int PendingFeedback { get; set; }

        public int RepliedFeedback { get; set; }

        public List<FeedbackDto> RecentFeedback { get; set; } = new();
    }
}
