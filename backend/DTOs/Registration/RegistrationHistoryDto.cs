namespace Claritycodex.DTOs.Registration
{
    public class RegistrationHistoryDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Fullname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string RequestedRole { get; set; } = string.Empty;

        public string? ApprovedRole { get; set; }

        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public int? ApprovedByUserId { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public int? RejectedByUserId { get; set; }
        public string? RejectedByName { get; set; }
        public DateTime? RejectedAt { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}