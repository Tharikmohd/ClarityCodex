namespace Claritycodex.DTOs.Expenses
{
    public class ExpenseDto
    {
        public int Id { get; set; }
        public string ExpenseTitle { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly ExpenseDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}