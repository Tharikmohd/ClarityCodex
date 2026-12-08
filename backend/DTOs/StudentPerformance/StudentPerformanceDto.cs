using Claritycodex.DTOs.Test;

namespace Claritycodex.DTOs.StudentPerformance
{
    public class StudentPerformanceDto
    {
        public string StudentCode { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;

        public int TotalTests { get; set; }

        public double TotalMarksObtained { get; set; }
        public double TotalMaxMarks { get; set; }
        public double OverallPercentage { get; set; }

        public List<SubjectPerformanceDto> Subjects { get; set; } = new();
        public List<TestHistoryDto> TestHistory { get; set; } = new();
    }
}