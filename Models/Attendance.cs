using Claritycodex.Enums;

namespace Claritycodex.Models
{
    public class Attendance
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public DateOnly Date { get; set; }

        public AttendanceStatus Status { get; set; }
        public DateTime MarkedAt { get; set; }

        public string? Remarks { get; set; }
    }
}