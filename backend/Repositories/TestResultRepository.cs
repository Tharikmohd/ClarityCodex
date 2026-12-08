using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class TestResultRepository : ITestResultRepository
    {
        private readonly AppDbContext appdb;
        public TestResultRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(TestResults testresult)
        {
            await appdb.testresults.AddAsync(testresult);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteAsync(TestResults testresults)
        {
              appdb.testresults.Remove(testresults);
              await appdb.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int studentId, int testId)
        {
            return await appdb.testresults.AnyAsync(tr => tr.StudentId == studentId && tr.TestId == testId);
        }

        public async Task<List<TestResults>> GetAllAsync()
        {
            return await appdb.testresults.Include(tr => tr.Student).Include(tr => tr.Test).ToListAsync();
        }

        public async Task<TestResults?> GetByIdAsync(int id)
        {
            return await appdb.testresults.Include(tr => tr.Student)
                        .Include(tr => tr.Test).FirstOrDefaultAsync(tr => tr.Id == id);
        }

        public async Task<List<TestResults>> GetByStudentCodeAsync(string studentcode)
        {
            return await appdb.testresults.Include(tr => tr.Student).Include(tr => tr.Test)
                    .Where(tr => tr.Student.StudentCode == studentcode).ToListAsync();
        }

        public async Task<List<TestResults>> GetByTestCodeAsync(string testcode)
        {
            return await appdb.testresults.Include(tr => tr.Test).Include(tr => tr.Student)
                    .Where(tr => tr.Test.TestCode == testcode).ToListAsync();
        }

        public async Task<List<TestResults>> GetResultsByParentUserIdAsync(int userid)
        {
            return await appdb.testresults.Include(tr => tr.Student).Include(tr => tr.Test).Where(a => a.Student.ParentStudents
            .Any(tr => tr.Parent.UserId == userid)).ToListAsync();
        }

        public async Task UpdateAsync(TestResults testresults)
        {
            appdb.testresults.Update(testresults);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<TestResults>> GetByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.testresults
                .Include(r => r.Test)
                .Where(r => r.StudentId == studentId &&
                            r.Test.TestDate.Month == month &&
                            r.Test.TestDate.Year == year)
                .OrderBy(r => r.Test.TestDate)
                .ToListAsync();
        }
    }
}
