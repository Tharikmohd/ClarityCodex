using Claritycodex.DTOs.Feedback;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IFeedbackRepository
    {
        Task AddAsync(Feedback feedback);
        Task<List<Feedback>> GetAllAsync();
        Task<Feedback?> GetByIdAsync(int id);
        Task<List<Feedback>> GetByParentIdAsync(int  userid);
        Task UpdateAsync(Feedback feedback);
        Task DeleteAsync(Feedback feedback);


    }
}
