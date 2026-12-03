namespace Claritycodex.DTOs.Dashboard
{
    public class ClassWiseStudentDto
    {
        public string ClassName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public int InactiveStudents { get; set; }
    }
}