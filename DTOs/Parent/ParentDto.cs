using Claritycodex.DTOs.ParentStudent;

namespace Claritycodex.DTOs.Parent
{
    public class ParentDto
    {
        public int Id { get; set; }
        public string ParentCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Mobileno { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int UserId { get; set; }
        public bool IsActive { get; set; }

        public List<ParentStudentDto> Students { get; set; } = new();
    }
}