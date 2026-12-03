namespace Claritycodex.DTOs.Dashboard
{
    public class StudentDashboardDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string Board { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public AttendanceStatisticsDto Attendance { get; set; } = new AttendanceStatisticsDto();

        public StudentFeeSummaryDto FeeSummary { get; set; } = new StudentFeeSummaryDto();

        public List<StudentTestResultDto> TestResults { get; set; } = new List<StudentTestResultDto>();

        public StudentLeaveSummaryDto LeaveSummary { get; set; } = new StudentLeaveSummaryDto();
    }
}