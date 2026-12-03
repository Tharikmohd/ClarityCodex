namespace Claritycodex.DTOs.Dashboard
{
    public class MonthlyExpenseTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal TotalExpenses { get; set; }
        public int TotalTransactions { get; set; }
        public decimal GrowthPercentage { get; set; }
    }
}