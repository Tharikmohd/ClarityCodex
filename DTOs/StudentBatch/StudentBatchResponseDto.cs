
namespace Claritycodex.DTOs.StudentBatch
{
    public class StudentBatchResponseDto
    {
        public bool success { get; set; }

        public string message { get; set; } = string.Empty;

        public StudentBatchDto? assignment_details { get; set; }

        public List<StudentBatchDto>? assignments { get; set; }
    }
}
