namespace Claritycodex.DTOs.FeeDashboard
{
    public class FeeDashboardSummaryDto
    {
        public decimal TotalFeesAssigned { get; set; }

        public decimal TotalCollected { get; set; }

        public decimal TotalPending { get; set; }

        public decimal TotalCancelledPayments { get; set; }

        public int TotalStudents { get; set; }

        public int TotalFeeRecords { get; set; }
    }
}