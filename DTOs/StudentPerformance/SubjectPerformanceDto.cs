namespace Claritycodex.DTOs.StudentPerformance
{
    public class SubjectPerformanceDto
    {
        public string Subject { get; set; } = string.Empty;
        public int TotalTests { get; set; }
        public double TotalMarksObtained { get; set; }
        public double TotalMaxMarks { get; set; }
        public double Percentage { get; set; }
    }
}