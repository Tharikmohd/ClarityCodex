using Claritycodex.Data;
using Claritycodex.DTOs.TestResults;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class StudentPerformanceRepository : IStudentPerformanceRepository
    {
        private readonly AppDbContext appdb;
        public StudentPerformanceRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task<List<TestResults>> GetResultsByStudentCodeAsync(string studentcode)
        {
            return await appdb.testresults
                .Include(sp => sp.Student)
                .Include(sp => sp.Test)
                .Where(sp => sp.Student.StudentCode == studentcode)
                .ToListAsync();
        }

        public async  Task<bool> IsStudentLinkedToParentAsync(int userid, string studentcode)
        {
            return await appdb.parentstudent.AnyAsync(ps =>ps.Parent.UserId == userid &&
                        ps.Student.StudentCode == studentcode);
        }

        
    }
}
