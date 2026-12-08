namespace Claritycodex.DTOs.Dashboard
{
    public class AttendanceStatisticsDto
    {
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
        public int TotalLate { get; set; }
        public int TotalLeave { get; set; }
        public int TotalStudentsMarked { get; set; }
        public decimal AttendancePercentage { get; set; }
        public int TotalExcusedAbsent { get; set; }
    }
}