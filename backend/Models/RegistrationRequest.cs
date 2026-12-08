
namespace Claritycodex.Models
{
    public class RegistrationRequest
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Fullname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Store the hashed password, never the plain password.
        public string PasswordHash { get; set; } = string.Empty;

        public string RequestedRole { get; set; } = string.Empty;

        public string OtpHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime OtpCreatedAt { get; set; }

        public DateTime OtpExpiresAt { get; set; }

        public bool IsApproved { get; set; } = false;

        public bool IsRejected { get; set; } = false;

        public bool IsOtpUsed { get; set; } = false;

        public int FailedAttempts { get; set; } = 0;

        public string? ApprovedRole { get; set; }

        public int? ApprovedByUserId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public int? RejectedByUserId { get; set; }

        public DateTime? RejectedAt { get; set; }

        public string? RejectionReason { get; set; }
    }
}
