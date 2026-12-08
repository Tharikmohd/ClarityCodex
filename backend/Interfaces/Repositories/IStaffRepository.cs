using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IStaffRepository
    {
        Task AddAsync(Staff staff);

        Task<List<Staff>> GetAllAsync();

        Task<Staff?> GetByStaffCodeAsync(string staffcode);

        Task<Staff?> GetByIdAsync(int id);

        Task UpdateAsync(Staff staff);

        Task<bool> DeleteAsync(Staff staff);

    }
}