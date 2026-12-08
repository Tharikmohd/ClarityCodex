namespace Claritycodex.DTOs.MonthlyReport
{
    public class MonthlyAttendanceDto
    {
        public int TotalDays { get; set; }

        public int Present { get; set; }

        public int Absent { get; set; }

        public int AbsentExcused { get; set; }

        public int Late { get; set; }

        public int Leave { get; set; }

        public int Holiday { get; set; }

        public double AttendancePercentage { get; set; }
    }
}