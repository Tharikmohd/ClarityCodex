using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Registration
{
    public class RejectRegistrationDto
    {
        [Required]
        public int RequestId { get; set; }

        [MaxLength(500)]
        public string? RejectionReason { get; set; }
    }
}