namespace Claritycodex.DTOs.Expenses
{
    public class ExpenseReportDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public decimal TotalExpenses { get; set; }
        public int TotalTransactions { get; set; }
    }
}