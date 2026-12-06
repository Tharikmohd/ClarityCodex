using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class MonthlyReportRepository : IMonthlyReportRepository
    {
        private readonly AppDbContext appdb;

        public MonthlyReportRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }

        public async Task<MonthlyReport?> GetByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.monthlyReports.FirstOrDefaultAsync(r =>
                    r.StudentId == studentId &&
                    r.Month == month &&
                    r.Year == year);
        }

        public async Task AddAsync(MonthlyReport report)
        {
            await appdb.monthlyReports.AddAsync(report);
            await appdb.SaveChangesAsync();
        }

        public async Task UpdateAsync(MonthlyReport report)
        {
            appdb.monthlyReports.Update(report);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<MonthlyReport>> GetAllAsync()
        {
            return await appdb.monthlyReports.Include(r => r.Student).OrderByDescending(r => r.Year)
                .ThenByDescending(r => r.Month).ToListAsync();
        }
    }
}