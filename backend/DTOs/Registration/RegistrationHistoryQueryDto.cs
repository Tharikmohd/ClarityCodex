using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Registration
{
    public class RegistrationHistoryQueryDto
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public string? Status { get; set; }
    }
}