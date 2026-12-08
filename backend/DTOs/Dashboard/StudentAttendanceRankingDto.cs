namespace Claritycodex.DTOs.Dashboard
{
    public class StudentAttendanceRankingDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public int TotalDaysMarked { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public decimal AttendancePercentage { get; set; }
        public int LateDays { get; set; }
        public int LeaveDays { get; set; }
    }
}