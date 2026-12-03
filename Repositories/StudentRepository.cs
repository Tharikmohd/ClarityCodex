using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext appdb;

        public StudentRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }
        public async Task AddAsync(Student student)
        {
            await appdb.student.AddAsync(student);
            await appdb.SaveChangesAsync();
        }

        public async Task<bool> DeleteStudent(string studentcode)
        {
            var student = await appdb.student
                .Include(s => s.ParentStudents)
                .FirstOrDefaultAsync(s => s.StudentCode == studentcode);

            if (student == null)
                return false;

            if (student.ParentStudents.Any())
                return false;

            appdb.student.Remove(student);
            await appdb.SaveChangesAsync();

            return true;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await appdb.student.ToListAsync(); 
        }

        public async Task<Student?> GetByStudentcodeAsync(string studentcode)
        {
            return await appdb.student
                .Include(s => s.ParentStudents)
                    .ThenInclude(sp => sp.Parent)
                .FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<Student?> GetByStudentid(int id)
        {
            return await appdb.student.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<Student>> GetStudentAsync()
        {
            return await appdb.student.Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent).ToListAsync();
        }

        public async Task<Student?> GetStudentWithUserAsync(string studentcode)
        {
            return await appdb.student
                    .FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task UpdateAsync(Student student)
        {
            appdb.student.Update(student);
            await appdb.SaveChangesAsync();
        }


        public async Task<List<Student>> GetStudentsByStaffUserIdAsync(int userId)
        {
            return await appdb.student
                .Where(s => s.StudentBatches.Any(sb =>
                    sb.IsActive &&
                    sb.ClassBatch.IsActive &&
                    sb.ClassBatch.Staff != null &&
                    sb.ClassBatch.Staff.UserId == userId))
                .ToListAsync();
        }

        public async Task<Student?> GetStudentByCodeForStaffAsync(string studentcode, int userId)
        {
            return await appdb.student
                .Include(s => s.ParentStudents)
                    .ThenInclude(ps => ps.Parent)
                .FirstOrDefaultAsync(s =>
                    s.StudentCode == studentcode &&
                    s.StudentBatches.Any(sb =>
                        sb.IsActive &&
                        sb.ClassBatch.IsActive &&
                        sb.ClassBatch.Staff != null &&
                        sb.ClassBatch.Staff.UserId == userId));
        }

        public async Task<bool> DeleteStudentForStaffAsync(string studentcode, int userId)
        {
            var student = await appdb.student
                .Include(s => s.ParentStudents)
                .FirstOrDefaultAsync(s =>
                    s.StudentCode == studentcode &&
                    s.StudentBatches.Any(sb =>
                        sb.IsActive &&
                        sb.ClassBatch.IsActive &&
                        sb.ClassBatch.Staff != null &&
                        sb.ClassBatch.Staff.UserId == userId));

            if (student == null || student.ParentStudents.Any())
                return false;

            appdb.student.Remove(student);
            await appdb.SaveChangesAsync();

            return true;
        }

        public async Task<Student?> GetStudentWithUserForStaffAsync(string studentcode, int userId)
        {
            return await appdb.student
                .FirstOrDefaultAsync(s =>
                    s.StudentCode == studentcode &&
                    s.StudentBatches.Any(sb =>
                        sb.IsActive &&
                        sb.ClassBatch.IsActive &&
                        sb.ClassBatch.Staff != null &&
                        sb.ClassBatch.Staff.UserId == userId));
        }

    }
}
