namespace Claritycodex.DTOs.ParentStudent
{
    public class ParentStudentDto
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public string Class { get; set; } = string.Empty;

    }
}