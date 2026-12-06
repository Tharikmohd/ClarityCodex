using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IFeeRepository
    {
        Task AddAsync(Fee fee);
        Task<List<Fee>> GetAllAsync();
        Task<Fee?> GetByIdAsync(int id);
        Task<List<Fee>> GetByStudentCodeAsync(string studentcode);
        Task<Student?> GetStudentByCodeAsync(string studentcode);
        Task<bool> UpdateAsync(Fee fee);
        Task<bool> DeleteAsync(int id);
        Task<List<Fee>> GetFeesByParentUserIdAsync(int userid);
        Task<List<Fee>> GetFeeByStudentCodeAsync(string studentcode);
        Task<bool> IsStudentLinkedToParentAsync(int userid, string studentcode);
        Task<List<Fee>> GetFeesByStudentAndMonthAsync(int studentId,int month,int year);




    }
}
