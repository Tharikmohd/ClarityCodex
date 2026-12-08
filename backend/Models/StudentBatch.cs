
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Models
{
    [Index(nameof(StudentId), nameof(BatchId))]
    public class StudentBatch
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int BatchId { get; set; }

        public ClassBatch ClassBatch { get; set; } = null!;

        public DateOnly AssignedDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(250)]
        public string? Remarks { get; set; }
    }
}
