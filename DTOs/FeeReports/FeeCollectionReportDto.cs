namespace Claritycodex.DTOs.FeeReports
{
    public class FeeCollectionReportDto
    {
        public decimal TotalCollected { get; set; }
        public int TotalTransactions { get; set; }

        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}