
using Claritycodex.DTOs.LeaveRequest;

namespace Claritycodex.DTOs.Dashboard
{
    public class StudentLeaveSummaryDto
    {
        public int TotalLeaveRequests { get; set; }

        public int PendingLeaveRequests { get; set; }

        public int ApprovedLeaveRequests { get; set; }

        public int RejectedLeaveRequests { get; set; }
        public int CancelledLeaveRequests { get; set; }
        public List<LeaveRequestDto> RecentLeaveRequests { get; set; } = new List<LeaveRequestDto>();
        
    }
}
