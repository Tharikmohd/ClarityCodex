namespace Claritycodex.DTOs.FeeReports
{
    public class MonthlyCollectionReportDto
    {
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public decimal TotalCollected { get; set; }
        public int TotalTransactions { get; set; }
    }
}