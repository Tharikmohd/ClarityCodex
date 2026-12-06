namespace Claritycodex.DTOs.MonthlyReport
{
    public class MonthlyTestResultDto
    {
        public string TestName { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public DateOnly TestDate { get; set; }

        public double ObtainedMarks { get; set; }

        public double MaximumMarks { get; set; }

        public double Percentage { get; set; }

        public string Grade { get; set; } = string.Empty;
    }
}