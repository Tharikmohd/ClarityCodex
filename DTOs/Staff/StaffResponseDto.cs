namespace Claritycodex.DTOs.Staff
{
    public class StaffResponseDto
    {
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;

        public int? user_id { get; set; }
        public string? email { get; set; }
        public string? staff_code { get; set; }
        public string? role { get; set; }
        public string? name { get; set; }
        public StaffDto? staff_details { get; set; }

        public List<StaffDto>? staffs { get; set; }
    }
}