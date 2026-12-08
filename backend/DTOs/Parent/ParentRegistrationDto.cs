using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Parent
{
    public class ParentRegistrationDto
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Fullname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Required")]
        [EmailAddress(ErrorMessage = "Invalid Email"), MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at leat 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must contains at 1 uppercase letter, 1 lowercase letter and 1 special character")]
        [DataType(DataType.Password)]

        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        [Compare("Password", ErrorMessage = "Password doesn't match")]
        [DataType(DataType.Password)]

        public string ConfirmPassword { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Mobileno { get; set; } = string.Empty;
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;
    }
}
