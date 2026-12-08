using System.ComponentModel.DataAnnotations;

namespace Claritycodex.DTOs.Announcement
{
    public class AnnouncementUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;
    }
}