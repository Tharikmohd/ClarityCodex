using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class FeeRepository : IFeeRepository
    {
        private readonly AppDbContext appdb;
        public FeeRepository(AppDbContext dbContext)
        {
            appdb = dbContext;
        }
        public async Task AddAsync(Fee fee)
        {
            await appdb.fee.AddAsync(fee);
            await appdb.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var fee = await appdb.fee.FindAsync(id);
            if (fee == null)
                return false;

            appdb.fee.Remove(fee);
            await appdb.SaveChangesAsync();
            return true;
        }

        public async Task<List<Fee>> GetAllAsync()
        {
            return await appdb.fee.Include(f => f.Student).OrderByDescending(a => a.DueDate).ToListAsync();
        }

        public async Task<Fee?> GetByIdAsync(int id)
        {
            return await appdb.fee.Include(f => f.Student).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Fee>> GetByStudentCodeAsync(string studentcode)
        {
            return await appdb.fee.Include(f => f.Student).Where(f => f.Student.StudentCode == studentcode).ToListAsync();
        }

        public async Task<List<Fee>> GetFeeByStudentCodeAsync(string studentcode)
        {
            return await appdb.fee.Include(f => f.Student).Include(f => f.Student.ParentStudents)
                    .Where(fp => fp.Student.StudentCode == studentcode).ToListAsync();
        }

        public async Task<List<Fee>> GetFeesByParentUserIdAsync(int userid)
        {
            return await appdb.fee.Include(f => f.Student).Where(f => f.Student.ParentStudents
                        .Any(ps => ps.Parent.UserId == userid)).OrderByDescending(f => f.DueDate).ToListAsync();
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentcode)
        {
            return await appdb.student.Include(s => s.ParentStudents).ThenInclude(ps => ps.Parent)
                            .FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<bool> IsStudentLinkedToParentAsync(int userid, string studentcode)
        {
            return await appdb.parentstudent.AnyAsync(ps => ps.Parent.UserId == userid &&
                        ps.Student.StudentCode == studentcode);
        }

        public async Task<bool> UpdateAsync(Fee fee)
        {
            appdb.fee.Update(fee);
            await appdb.SaveChangesAsync();
            return true;
        }

        public async Task<List<Fee>> GetFeesByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.fee
                .Where(f => f.StudentId == studentId &&
                            f.DueDate.Month == month &&
                            f.DueDate.Year == year)
                .OrderBy(f => f.DueDate).ToListAsync();
        }


    }
}
