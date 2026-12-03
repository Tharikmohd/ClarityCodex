namespace Claritycodex.DTOs.ClassBatch
{
    public class ClassBatchResponseDto
    {
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;

        public ClassBatchDto? batch_details { get; set; }

        public List<ClassBatchDto>? batches { get; set; }
    }
}