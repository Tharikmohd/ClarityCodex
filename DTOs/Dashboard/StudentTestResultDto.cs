
namespace Claritycodex.DTOs.Dashboard
{
    public class StudentTestResultDto
    {
        public string TestCode { get; set; } = string.Empty;

        public string TestName { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public DateOnly TestDate { get; set; }

        public double Marks { get; set; }

        public double MaxMarks { get; set; }

        public decimal Percentage { get; set; }

        public string Grade { get; set; } = string.Empty;
    }
}
