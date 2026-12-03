using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is Required")]
        [MaxLength(100)]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        public string password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is Required")]
        public string role { get; set; } = string.Empty;
    }
}
