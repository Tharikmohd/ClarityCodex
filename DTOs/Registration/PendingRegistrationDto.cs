
namespace Claritycodex.DTOs.Registration
{
    public class PendingRegistrationDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Fullname { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string RequestedRole { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
