namespace Claritycodex.DTOs.OverdueFee
{
    public class OverdueFeeDto
    {
        public int FeeId { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FeeTitle { get; set; } = string.Empty;
        public decimal FeeAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public DateOnly DueDate { get; set; }
        public int OverdueDays { get; set; }
    }
}