namespace Claritycodex.DTOs.Dashboard
{
    public class StudentOutstandingFeeDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public decimal TotalFees { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal PendingAmount { get; set; }
    }
}