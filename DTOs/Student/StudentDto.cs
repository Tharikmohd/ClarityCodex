using Claritycodex.DTOs.ParentStudent;

namespace Claritycodex.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string StudentCode { get; set; } = string.Empty;
        public string Admissionno { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public string SchoolName { get; set; } = string.Empty;
        public string Board { get; set; } = string.Empty;
        public DateOnly AdmissionDate { get; set; }
        public bool IsActive { get; set; }

        public List<StudentParentDto> Parents { get; set; } = new();
    }
}