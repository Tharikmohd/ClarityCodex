namespace Claritycodex.DTOs.Chatbot
{
    public class ChatResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Reply { get; set; } = string.Empty;

        public bool RequiresStudentSelection { get; set; } = false;

        public List<ChatStudentOptionDto> Students { get; set; } = new();

        public int? SelectedStudentId { get; set; }
    }

    public class ChatStudentOptionDto
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string StudentCode { get; set; } = string.Empty;

        public string Class { get; set; } = string.Empty;
    }
}