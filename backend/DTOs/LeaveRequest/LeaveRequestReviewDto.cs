using Claritycodex.Enums;

namespace Claritycodex.DTOs.LeaveRequest
{
    public class LeaveRequestReviewDto
    {
        public LeaveRequestStatus Status { get; set; }
        public string? ReviewRemarks { get; set; }
    }
}