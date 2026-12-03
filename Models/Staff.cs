using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Models
{
    [Index(nameof(StaffCode), IsUnique = true)]
    public class Staff
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(10)]
        public string StaffCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string MobileNo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Qualification { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        public DateOnly JoiningDate { get; set; }

        public bool IsActive { get; set; } = true;

        public User User { get; set; } = null!;
    }
}