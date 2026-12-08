using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IClassBatchRepository
    {
        Task AddAsync(ClassBatch batch);

        Task<List<ClassBatch>> GetAllAsync();

        Task<ClassBatch?> GetByCodeAsync(string batchcode);

        Task<ClassBatch?> GetByIdAsync(int id);

        Task UpdateAsync(ClassBatch batch);

        Task<bool> DeleteAsync(ClassBatch batch);

        Task<Staff?> GetStaffByIdAsync(int staffId);
    }
}