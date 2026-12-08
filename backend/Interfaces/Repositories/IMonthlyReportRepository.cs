using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IMonthlyReportRepository
    {
        Task<MonthlyReport?> GetByStudentAndMonthAsync(int studentId,int month, int year);

        Task AddAsync(MonthlyReport report);

        Task UpdateAsync(MonthlyReport report);

        Task<List<MonthlyReport>> GetAllAsync();
    }
}