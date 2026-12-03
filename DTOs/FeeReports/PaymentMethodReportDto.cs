namespace Claritycodex.DTOs.FeeReports
{
    public class PaymentMethodReportDto
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal TotalCollected { get; set; }
        public int TotalTransactions { get; set; }
    }
}