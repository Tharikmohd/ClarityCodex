namespace Claritycodex.DTOs.Dashboard
{
    public class StudentStatisticsDto
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int InactiveStudents { get; set; }
        public int NewAdmissionsThisMonth { get; set; }
    }
}