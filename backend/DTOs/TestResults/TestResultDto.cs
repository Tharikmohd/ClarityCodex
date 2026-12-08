namespace Claritycodex.DTOs.TestResults
{
    public class TestResultDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public double Marks { get; set; }
        public double MaxMarks { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}
