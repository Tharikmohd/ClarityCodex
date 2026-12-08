using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Models
{
    [Index(nameof(BatchCode), IsUnique = true)]
    public class ClassBatch
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string BatchCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ClassName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string BatchName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string AcademicYear { get; set; } = string.Empty;

        public int? StaffId { get; set; }

        public Staff? Staff { get; set; }

        public int Capacity { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}