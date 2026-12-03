
namespace Claritycodex.DTOs.Dashboard
{
    public class StudentFeeSummaryDto
    {
        public decimal TotalFees { get; set; }

        public decimal TotalPaid { get; set; }

        public decimal PendingFees { get; set; }

        public decimal OverdueFees { get; set; }
    }
}
