using Claritycodex.Migrations;

namespace Claritycodex.DTOs.Test
{
    public class TestCreateDto
    {
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public double MaxMarks { get; set; }
        public DateOnly TestDate { get; set; }
        
    }
}
