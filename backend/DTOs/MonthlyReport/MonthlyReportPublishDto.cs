using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.MonthlyReport
{
    public class MonthlyReportPublishDto
    {
        [Required]
        public int StudentId { get; set; }

        [Range(1, 12)]
        public int Month { get; set; }

        [Range(2020, 2100)]
        public int Year { get; set; }
    }
}