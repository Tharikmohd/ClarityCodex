using System.ComponentModel.DataAnnotations;

namespace Claritycodex.Models
{
    public class TeacherRemark
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        [Required]
        public string Remark { get; set; } = string.Empty;

        public int CreatedBy { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}