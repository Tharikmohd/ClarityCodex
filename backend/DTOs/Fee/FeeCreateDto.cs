namespace Claritycodex.DTOs.Fee
{
    public class FeeCreateDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
