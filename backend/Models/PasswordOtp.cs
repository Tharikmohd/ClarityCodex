namespace Claritycodex.Models
{
    public class PasswordOtp
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }

        public string OtpHash { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public int FailedAttempts { get; set; } = 0;
    }
}