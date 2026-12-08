using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Auth
{
    public class ChangePasswordRequestDto
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;
    }
}