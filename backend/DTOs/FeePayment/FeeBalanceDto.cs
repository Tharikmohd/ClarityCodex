namespace Claritycodex.DTOs.FeePayment
{
    public class FeeBalanceDto
    {
        public int FeeId { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal TotalFee { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal Balance { get; set; }
    }
}