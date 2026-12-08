using Claritycodex.Enums;

namespace Claritycodex.DTOs.Attendance
{
    public class AttendanceCreateDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}
