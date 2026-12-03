using Claritycodex.Enums;

namespace Claritycodex.DTOs.Attendance
{
    public class AttendanceUpdateDto
    {
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}