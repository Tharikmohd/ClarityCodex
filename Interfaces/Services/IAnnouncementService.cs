using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Announcement;

namespace Claritycodex.Interfaces.Services
{
    public interface IAnnouncementService
    {
        Task<AuthResponseDto> CreateAnnouncementAsync(int userid, AnnouncementCreateDto dto);

        Task<List<AnnouncementDto>> GetAllAnnouncementsAsync();

        Task<AnnouncementDto?> GetAnnouncementByIdAsync(int id);

        Task<AuthResponseDto> UpdateAnnouncementAsync(int id, AnnouncementUpdateDto dto);

        Task<AuthResponseDto> DeleteAnnouncementAsync(int id);
    }
}