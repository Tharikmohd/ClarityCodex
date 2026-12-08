namespace Claritycodex.DTOs.TestResults
{
    public class TestResultCreateDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public double Marks { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}
