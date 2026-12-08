namespace Claritycodex.DTOs.Dashboard
{
    public class DashboardOverviewDto
    {
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }

        public decimal TotalCollection { get; set; }
        public decimal PendingFees { get; set; }
        public decimal OverdueFees { get; set; }

        public decimal TotalExpenses { get; set; }
        public decimal NetIncome { get; set; }

        public decimal TodayAttendancePercentage { get; set; }
    }
}