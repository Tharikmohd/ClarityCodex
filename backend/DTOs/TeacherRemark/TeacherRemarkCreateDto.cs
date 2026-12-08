using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.TeacherRemark
{
    public class TeacherRemarkCreateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public string Remark { get; set; } = string.Empty;

        [Range(1, 12)]
        public int Month { get; set; }

        [Range(2020, 2100)]
        public int Year { get; set; }
    }
}