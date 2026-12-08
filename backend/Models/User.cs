namespace Claritycodex.Models;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Fullname { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public bool WhatsAppOptIn { get; set; } = false;
    public int TokenVersion { get; set; } = 1;
    public int FailedLoginAttempts { get; set; } = 0;

    public DateTime? LockoutEnd { get; set; }

    // One-to-One navigation
    public Parent? Parent { get; set; }
    public Staff? Staff { get; set; }
}