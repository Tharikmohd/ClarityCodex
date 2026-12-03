
namespace Claritycodex.DTOs.Dashboard
{
    public class StaffDashboardDto
    {
        // Assigned batches and students
        public int TotalAssignedBatches { get; set; }
        public int TotalAssignedStudents { get; set; }

        // Today's attendance
        public int TodayAttendanceMarked { get; set; }
        public decimal TodayAttendancePercentage { get; set; }

        // Leave requests
        public int TotalLeaveRequests { get; set; }
        public int PendingLeaveRequests { get; set; }

        // Feedback
        public int TotalFeedback { get; set; }
        public int PendingFeedback { get; set; }
    }
}
