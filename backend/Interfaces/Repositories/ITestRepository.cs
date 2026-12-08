using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface ITestRepository
    {
        Task AddAsync(Test test);
        Task<List<Test>> GetAllTestAsync();
        Task<Test?> GetTestbyIdAsync(int id);
        Task UpdateTestAsync(Test test);
        Task DeleteTestAsync(Test test);
        Task<Test?> GetTestByCodeAsync(string testcode);
        Task<bool> ExistsByDetailsAsync(string testName, DateOnly testDate,string className,string subject, int? excludeTestId = null);

        Task<List<Test>> GetUpcomingTestsByParentUserIdAsync(int userId,DateOnly fromDate);
        Task<List<Test>> GetUpcomingTestsByClassAsync(string className,DateOnly fromDate);


    }
}
