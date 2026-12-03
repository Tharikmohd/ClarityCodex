namespace Claritycodex.Models
{
    public class FeePayment
    {
        public int Id { get; set; }
        public int FeeId { get; set; }
        public Fee Fee { get; set; } = null!;
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentReference { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public bool IsCancelled { get; set; } = false;

        public string? CancellationReason { get; set; }
    }
}