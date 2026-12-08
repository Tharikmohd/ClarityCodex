namespace Claritycodex.DTOs.LeaveRequest
{
    public class LeaveRequestCreateDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}