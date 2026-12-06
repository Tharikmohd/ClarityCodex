namespace Claritycodex.DTOs.MonthlyReport
{
    public class MonthlyReportDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentCode { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string Class { get; set; } = string.Empty;

        public int Month { get; set; }

        public int Year { get; set; }

        public bool IsPublished { get; set; }

        public DateTime? PublishedAt { get; set; }

        // Attendance summary
        public MonthlyAttendanceDto Attendance { get; set; } = new();

        // Test performance
        public List<MonthlyTestResultDto> TestResults { get; set; } = new();

        // Fee summary
        public decimal TotalFees { get; set; }

        public decimal TotalPaid { get; set; }

        public decimal PendingAmount { get; set; }

        // Teacher remarks
        public List<string> TeacherRemarks { get; set; } = new();
    }
}