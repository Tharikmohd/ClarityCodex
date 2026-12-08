using Claritycodex.Enums;

namespace Claritycodex.DTOs.Attendance
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public DateTime MarkedAt { get; set; }
        public string? Remarks { get; set; }
    }
}
