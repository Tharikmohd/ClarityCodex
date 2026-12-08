using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Student
{
    public class StudentCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Class { get; set; } = string.Empty;

        [Required]
        public string SchoolName { get; set; } = string.Empty;

        [Required]
        public string Board { get; set; } = string.Empty;

        [Required]
        public DateOnly AdmissionDate { get; set; }

    }
}
