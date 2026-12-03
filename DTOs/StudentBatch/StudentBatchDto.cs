
namespace Claritycodex.DTOs.StudentBatch
{
    public class StudentBatchDto
    {
        public int Id { get; set; }

        public string StudentCode { get; set; } = string.Empty;

        public string StudentName { get; set; } = string.Empty;

        public string BatchCode { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string BatchName { get; set; } = string.Empty;

        public DateOnly AssignedDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public bool IsActive { get; set; }

        public string? Remarks { get; set; }
    }
}
