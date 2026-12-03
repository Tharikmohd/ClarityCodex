namespace Claritycodex.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public DateOnly TestDate { get; set; }
        public double MaxMarks { get; set; }
        public bool IsActive { get; set; }
    }
}
