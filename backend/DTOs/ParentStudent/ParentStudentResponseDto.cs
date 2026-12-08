using System.Text.Json.Serialization;
using Claritycodex.DTOs.Parent;
using Claritycodex.DTOs.Student;

namespace Claritycodex.DTOs.ParentStudent
{
    public class ParentStudentResponseDto
    {
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? student_code { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? name { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<ParentDto>? parents { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<StudentDto>? students { get; set; }
    }
}
