namespace Claritycodex.DTOs.Staff
{
    public class StaffUpdateDto
    {
        public string FullName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public DateOnly JoiningDate { get; set; }
    }
}