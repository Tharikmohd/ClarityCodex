namespace Claritycodex.DTOs.Staff
{
    public class StaffDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string StaffCode { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public DateOnly JoiningDate { get; set; }
        public bool IsActive { get; set; }
    }
}