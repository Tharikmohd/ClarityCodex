namespace Claritycodex.DTOs.Feedback
{
    public class FeedbackCreateDto
    {
        public string? StudentCode { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}