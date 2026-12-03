namespace Claritycodex.DTOs.Fee
{
    public class FeeDto
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
