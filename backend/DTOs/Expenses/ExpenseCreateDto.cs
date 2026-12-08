namespace Claritycodex.DTOs.Expenses
{
    public class ExpenseCreateDto
    {
        public string ExpenseTitle { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly ExpenseDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}