
namespace Claritycodex.DTOs.Dashboard
{
    public class AdminDashboardDto
    {
        // User statistics
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int TotalStaff { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalParents { get; set; }
        public int TotalBatches { get; set; }

        // Financial statistics
        public decimal TotalCollection { get; set; }
        public decimal PendingFees { get; set; }
        public decimal OverdueFees { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetIncome { get; set; }

        // Attendance
        public decimal TodayAttendancePercentage { get; set; }

        // Feedback
        public int TotalFeedback { get; set; }
        public int PendingFeedback { get; set; }
        public int RepliedFeedback { get; set; }

        // Leave requests
        public int TotalLeaveRequests { get; set; }
        public int PendingLeaveRequests { get; set; }
        public int ApprovedLeaveRequests { get; set; }
        public int RejectedLeaveRequests { get; set; }
    }
}
