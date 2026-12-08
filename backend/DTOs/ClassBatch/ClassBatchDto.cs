namespace Claritycodex.DTOs.ClassBatch
{
    public class ClassBatchDto
    {
        public int Id { get; set; }
        public string BatchCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public int? StaffId { get; set; }
        public string? StaffCode { get; set; }
        public string? StaffName { get; set; }
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}