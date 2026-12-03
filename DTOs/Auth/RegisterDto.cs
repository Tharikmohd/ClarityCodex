using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Auth
{
    public class RegisterDto
    {
        [Required]
        [MaxLength(100)]
        public string username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string fullname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Inalid Email format")]
        [MaxLength(100)]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is Required")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at leat 8 characters long.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must contains at 1 uppercase letter, 1 lowercase letter and 1 special character")]
        [DataType(DataType.Password)]
        public string password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Confirm Password")]
        [Compare("password", ErrorMessage = "Password doesn't match")]
        [DataType(DataType.Password)]
        public string confirmpassword { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string role { get; set; } = string.Empty;




    }
}
