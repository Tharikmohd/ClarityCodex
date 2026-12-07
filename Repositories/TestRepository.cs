using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class TestRepository : ITestRepository
    {
        private readonly AppDbContext appdb;
        public TestRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(Test test)
        {
            await appdb.test.AddAsync(test);
            await appdb.SaveChangesAsync();
        }

        public async Task DeleteTestAsync(Test test)
        {
            appdb.test.Remove(test);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<Test>> GetAllTestAsync()
        {
            return await appdb.test.ToListAsync();
        }

        public async Task<Test?> GetTestByCodeAsync(string testcode)
        {
            return await appdb.test.FirstOrDefaultAsync(t => t.TestCode == testcode);
        }

        public async Task<Test?> GetTestbyIdAsync(int id)
        {
            return await appdb.test.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateTestAsync(Test test)
        {
            appdb.test.Update(test);
            await appdb.SaveChangesAsync();
        }

        public async Task<bool> ExistsByDetailsAsync(string testName,DateOnly testDate,string className,string subject, int? excludeTestId = null)
        {
            return await appdb.test.AnyAsync(t =>
                t.TestName == testName &&
                t.TestDate == testDate &&
                t.Class == className &&
                t.Subject == subject &&
                            (excludeTestId == null || t.Id != excludeTestId));
        }

        public async Task<List<Test>> GetUpcomingTestsByParentUserIdAsync(int userId,DateOnly fromDate)
        {
            return await appdb.test.Where(t =>
                    t.IsActive &&
                    t.TestDate >= fromDate &&
                    appdb.student.Any(s =>
                        s.Class == t.Class &&
                        s.ParentStudents.Any(ps =>
                            ps.Parent.UserId == userId))).OrderBy(t => t.TestDate).ToListAsync();
        }


        public async Task<List<Test>> GetUpcomingTestsByClassAsync(string className,DateOnly fromDate)
        {
            return await appdb.test.Where(t => t.IsActive &&
                    t.Class == className && t.TestDate >= fromDate)
                .OrderBy(t => t.TestDate).ToListAsync();
        }
    }
}
