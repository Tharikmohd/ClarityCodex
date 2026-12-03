using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IParentRepository
    {
        Task<Parent?> GetUserIdAsync(int userid);
        Task<Parent?> GetbyParentcodeAsync(string parentcode);
        Task AddAsync(Parent parent);

        Task UpdateAsync(Parent parent);

        Task<Parent?> GetParentWithUserAsync(string parentcode);

        Task<bool> DeleteParentAsync(string parentcode);
        Task<List<Parent>> GetParentAsync();
    }
}
