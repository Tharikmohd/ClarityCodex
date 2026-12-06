namespace Claritycodex.DTOs.TeacherRemark
{
    public class TeacherRemarkDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string Remark { get; set; } = string.Empty;

        public int CreatedBy { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}