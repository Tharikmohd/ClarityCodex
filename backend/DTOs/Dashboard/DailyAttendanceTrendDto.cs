namespace Claritycodex.DTOs.Dashboard
{
    public class DailyAttendanceTrendDto
    {
        public DateOnly Date { get; set; }
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
        public int TotalLate { get; set; }
        public int TotalLeave { get; set; }
        public decimal AttendancePercentage { get; set; }
    }
}