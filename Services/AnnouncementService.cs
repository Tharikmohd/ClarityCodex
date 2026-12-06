
using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Announcement;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Templates;

namespace Claritycodex.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly IAnnouncementRepository announcementRepo;
        private readonly IParentRepository parentRepo;
        private readonly INotificationService notificationService;

        public AnnouncementService(
            IAnnouncementRepository repo,
            IParentRepository prepo,
            INotificationService notService)
        {
            announcementRepo = repo;
            parentRepo = prepo;
            notificationService = notService;
        }

        // Create Announcement
        public async Task<AuthResponseDto> CreateAnnouncementAsync(int userid,AnnouncementCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) ||
                string.IsNullOrWhiteSpace(dto.Message))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Announcement title and message are required"
                };
            }

            var announcement = new Announcement
            {
                Title = dto.Title.Trim(),
                Message = dto.Message.Trim(),
                CreatedBy = userid,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            await announcementRepo.AddAsync(announcement);

            // Get all parents
            var parents = await parentRepo.GetParentAsync();

            foreach (var parent in parents)
            {
                if (!parent.IsActive ||
                    parent.User == null ||
                    !parent.User.IsActive)
                {
                    continue;
                }

                string[] parameters =
                    WhatsAppNotificationTemplates.Announcement.GetParameters(
                        announcement.Title,
                        announcement.Message);

                await notificationService.CreateAsync(
                    parent.UserId,
                    "Centre Announcement",
                    announcement.Message,
                    "Announcement",
                    WhatsAppNotificationTemplates.Announcement.Name,
                    WhatsAppNotificationTemplates.LanguageCode,
                    parameters,
                    $"Announcement:{announcement.Id}:User:{parent.UserId}");
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Announcement created and notifications sent successfully"
            };
        }

        // Get All Announcements
        public async Task<List<AnnouncementDto>> GetAllAnnouncementsAsync()
        {
            var announcements = await announcementRepo.GetAllAsync();

            return announcements.Select(a => new AnnouncementDto
            {
                Id = a.Id,
                Title = a.Title,
                Message = a.Message,
                CreatedBy = a.CreatedBy,
                CreatedAt = a.CreatedAt,
                IsActive = a.IsActive
            }).ToList();
        }

        // Get Announcement By ID
        public async Task<AnnouncementDto?> GetAnnouncementByIdAsync(int id)
        {
            var announcement = await announcementRepo.GetByIdAsync(id);

            if (announcement == null)
                return null;

            return new AnnouncementDto
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Message = announcement.Message,
                CreatedBy = announcement.CreatedBy,
                CreatedAt = announcement.CreatedAt,
                IsActive = announcement.IsActive
            };
        }

        // Update Announcement
        public async Task<AuthResponseDto> UpdateAnnouncementAsync(int id,AnnouncementUpdateDto dto)
        {
            var announcement = await announcementRepo.GetByIdAsync(id);

            if (announcement == null || !announcement.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Active announcement not found"
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Title) ||
                string.IsNullOrWhiteSpace(dto.Message))
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Announcement title and message are required"
                };
            }

            announcement.Title = dto.Title.Trim();
            announcement.Message = dto.Message.Trim();

            await announcementRepo.UpdateAsync(announcement);

            return new AuthResponseDto
            {
                success = true,
                message = "Announcement updated successfully"
            };
        }

        // Delete Announcement (Soft Delete)
        public async Task<AuthResponseDto> DeleteAnnouncementAsync(int id)
        {
            var announcement = await announcementRepo.GetByIdAsync(id);

            if (announcement == null || !announcement.IsActive)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Active announcement not found"
                };
            }

            announcement.IsActive = false;

            await announcementRepo.UpdateAsync(announcement);

            return new AuthResponseDto
            {
                success = true,
                message = "Announcement deleted successfully"
            };
        }
    }
}
