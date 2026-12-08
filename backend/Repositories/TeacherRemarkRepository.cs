using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class TeacherRemarkRepository : ITeacherRemarkRepository
    {
        private readonly AppDbContext appdb;

        public TeacherRemarkRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }

        public async Task AddAsync(TeacherRemark remark)
        {
            await appdb.teacherRemarks.AddAsync(remark);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<TeacherRemark>> GetByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.teacherRemarks
                .Where(r => r.StudentId == studentId &&
                            r.Month == month &&
                            r.Year == year)
                .OrderByDescending(r => r.CreatedAt).ToListAsync();
        }
    }
}