
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IStudentBatchRepository
    {
        Task AddAsync(StudentBatch assignment);

        Task<List<StudentBatch>> GetAllAsync();

        Task<StudentBatch?> GetByIdAsync(int id);

        Task<StudentBatch?> GetByStudentAndBatchAsync(int studentId, int batchId);

        Task<List<StudentBatch>> GetByStudentIdAsync(int studentId);

        Task<List<StudentBatch>> GetByBatchIdAsync(int batchId);

        Task UpdateAsync(StudentBatch assignment);

        Task<Student?> GetStudentByCodeAsync(string studentCode);

        Task<ClassBatch?> GetBatchByCodeAsync(string batchCode);
    }
}
