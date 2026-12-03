namespace Claritycodex.DTOs.Dashboard
{
    public class ParentDashboardDto
    {
        public string ParentCode { get; set; } = string.Empty;
        public string ParentName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public int TotalStudents { get; set; }

        public List<StudentDashboardDto> Students { get; set; } = new List<StudentDashboardDto>();
        public ParentFeedbackSummaryDto FeedbackSummary { get; set; } = new();

    }
}
