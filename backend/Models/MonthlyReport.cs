using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Claritycodex.Models
{

    [Index(nameof(StudentId), nameof(Month), nameof(Year), IsUnique = true)]
    public class MonthlyReport
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        [Range(1, 12)]
        public int Month { get; set; }

        public int Year { get; set; }

        public int PublishedBy { get; set; }

        public DateTime? PublishedAt { get; set; }

        public bool IsPublished { get; set; } = false;
    }
}