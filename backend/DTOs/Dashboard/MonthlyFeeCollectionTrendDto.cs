namespace Claritycodex.DTOs.Dashboard
{
    public class MonthlyFeeCollectionTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal TotalCollected { get; set; }
        public int TotalTransactions { get; set; }
        public decimal GrowthPercentage { get; set; }
    }
}