namespace Claritycodex.DTOs.FeePayment
{
    public class FeePaymentDto
    {
        public int Id { get; set; }
        public int FeeId { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal FeeAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentReference { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public bool IsCancelled { get; set; }

        public string? CancellationReason { get; set; }
    }
}