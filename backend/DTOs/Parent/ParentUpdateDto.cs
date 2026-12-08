using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Parent
{
    public class ParentUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Mobileno { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;
    }
}
