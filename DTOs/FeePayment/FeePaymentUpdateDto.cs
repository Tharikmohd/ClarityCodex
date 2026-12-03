namespace Claritycodex.DTOs.FeePayment
{
    public class FeePaymentUpdateDto
    {
        public decimal PaidAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Remarks { get; set; }
    }
}