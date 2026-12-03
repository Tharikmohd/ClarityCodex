using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Otp { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]+$",
            ErrorMessage = "Password must contain uppercase, lowercase, number and special character."
        )]
        public string NewPassword { get; set; } = string.Empty;
    }
}