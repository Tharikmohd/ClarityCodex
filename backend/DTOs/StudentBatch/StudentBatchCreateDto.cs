
namespace Claritycodex.DTOs.StudentBatch
{
    public class StudentBatchCreateDto
    {
        public string StudentCode { get; set; } = string.Empty;

        public string BatchCode { get; set; } = string.Empty;

        public DateOnly AssignedDate { get; set; }

        public string? Remarks { get; set; }
    }
}
