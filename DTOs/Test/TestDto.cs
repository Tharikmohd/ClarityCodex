namespace Claritycodex.DTOs.Test
{
    public class TestDto
    {
        public int Id { get; set; }
        public string TestCode { get; set; } = string.Empty;

        public string TestName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public double MaxMarks { get; set; }
        public DateOnly TestDate { get; set; }
    }
}
