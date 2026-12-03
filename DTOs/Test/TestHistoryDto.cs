namespace Claritycodex.DTOs.Test
{
    public class TestHistoryDto
    {
        public int Id { get; set; }
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateOnly TestDate { get; set; }
        public double Marks { get; set; }
        public double MaxMarks { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}