namespace Claritycodex.DTOs.Dashboard
{
    public class MonthlyFinancialDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal TotalCollection { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetIncome { get; set; }
    }
}
