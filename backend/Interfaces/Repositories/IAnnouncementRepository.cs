using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IAnnouncementRepository
    {
        Task AddAsync(Announcement announcement);
        Task<List<Announcement>> GetAllAsync();
        Task<Announcement?> GetByIdAsync(int id);
        Task UpdateAsync(Announcement announcement);
        Task DeleteAsync(Announcement announcement);
    }
}