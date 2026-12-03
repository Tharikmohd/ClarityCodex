namespace Claritycodex.DTOs.ClassBatch
{
    public class ClassBatchCreateDto
    {
        public string ClassName { get; set; } = string.Empty;
        public string BatchName { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public int? StaffId { get; set; }
        public int Capacity { get; set; }
    }
}