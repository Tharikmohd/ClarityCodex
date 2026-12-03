namespace Claritycodex.DTOs.Expenses
{
    public class ExpenseCategoryReportDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal TotalExpenses { get; set; }
        public int TotalTransactions { get; set; }

    }
}
