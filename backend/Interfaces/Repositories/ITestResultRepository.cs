using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface ITestResultRepository
    {
        Task AddAsync(TestResults testresult);
        Task <List<TestResults>> GetAllAsync();
        Task <TestResults?> GetByIdAsync(int id);
        Task <List<TestResults>> GetByStudentCodeAsync(string studentcode);
        Task <List<TestResults>> GetByTestCodeAsync(string testcode);
        Task <bool> ExistsAsync(int studentId, int testId);
        Task UpdateAsync(TestResults testresults);
        Task DeleteAsync(TestResults testresults);
        Task<List<TestResults>> GetResultsByParentUserIdAsync(int userid);
        Task<List<TestResults>> GetByStudentAndMonthAsync(int studentId,int month,int year);

    }
}
