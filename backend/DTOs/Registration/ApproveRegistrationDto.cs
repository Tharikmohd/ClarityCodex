
using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Registration
{
    public class ApproveRegistrationDto
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        [RegularExpression(@"^\d{6}$")]
        public string Otp { get; set; } = string.Empty;

        [Required]
        public string ApprovedRole { get; set; } = string.Empty;
    }
}