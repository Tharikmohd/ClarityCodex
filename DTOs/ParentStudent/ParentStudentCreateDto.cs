using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.ParentStudent
{
    public class ParentStudentCreateDto
    {
        [Required]
        public string ParentCode { get; set; } = string.Empty;
        [Required]
        public string StudentCode { get; set; } = string.Empty;
    }
}
