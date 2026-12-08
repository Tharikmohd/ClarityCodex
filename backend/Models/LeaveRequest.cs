using Claritycodex.Enums;

namespace Claritycodex.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public LeaveRequestStatus Status { get; set; }
        public string ReviewRemarks { get; set; } = string.Empty;

    }
}
