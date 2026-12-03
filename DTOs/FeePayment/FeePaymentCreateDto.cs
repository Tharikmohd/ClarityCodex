namespace Claritycodex.DTOs.FeePayment
{
    public class FeePaymentCreateDto
    {
        public int FeeId { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}