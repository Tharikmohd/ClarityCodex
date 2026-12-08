using Claritycodex.Data;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Models;
using Microsoft.EntityFrameworkCore;

namespace Claritycodex.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext appdb;
        public AttendanceRepository(AppDbContext dbcontext)
        {
            appdb = dbcontext;
        }
        public async Task AddAsync(Attendance attendance)
        {
            await appdb.attendance.AddAsync(attendance);
            await appdb.SaveChangesAsync();

        }

        public async Task DeleteAsync(Attendance attendance)
        {
             appdb.attendance.Remove(attendance);
            await appdb.SaveChangesAsync();
        }

        public async Task<List<Attendance>> GetAllAsync()
        {
            return await appdb.attendance.Include(a => a.Student).OrderByDescending(a => a.Date).ToListAsync();
        }

        public async Task<List<Attendance>> GetAttendanceByDateAsync(DateOnly date)
        {
            return await appdb.attendance.Include(a => a.Student).Where(a => a.Date == date).ToListAsync();
        }

        public async Task<Attendance?> GetAttendanceByIdAsync(int id)
        {
            return await appdb.attendance.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Attendance>> GetAttendanceByParentUserIdAsync(int userid)
        {
            return await appdb.attendance.Include(a => a.Student).Where(a => a.Student.ParentStudents
                            .Any(ps => ps.Parent.UserId == userid)).OrderByDescending(a => a.Date).ToListAsync();
                
        }

        public Task<Attendance?> GetAttendanceByStudentCodeAndDateAsync(string studentcode, DateOnly date)
        {
            return appdb.attendance.Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.Student.StudentCode == studentcode && a.Date == date);
        }

        public async Task<List<Attendance>> GetAttendanceByStudentCodeAsync(string studentcode)
        {
            return await appdb.attendance.Include(a => a.Student)
                .Where(a => a.Student.StudentCode == studentcode).OrderByDescending(a => a.Date).ToListAsync();
        }

        public async Task<Student?> GetStudentByCodeAsync(string studentcode)
        {
            return await appdb.student.Include(s => s.ParentStudents).ThenInclude(ps => ps.Parent)
                        .ThenInclude(p => p.User).FirstOrDefaultAsync(s => s.StudentCode == studentcode);
        }

        public async Task<bool> IsAttendanceExistsAsync(int studentid, DateOnly date)
        {
            return await appdb.attendance.AnyAsync(s => s.StudentId == studentid && s.Date == date);
        }

        public async Task UpdateAsync(Attendance attendance)
        {
             appdb.attendance.Update(attendance);
            await appdb.SaveChangesAsync();

        }

        public async Task<List<Attendance>> GetAttendanceByStudentAndMonthAsync(int studentId,int month,int year)
        {
            return await appdb.attendance
                .Where(a => a.StudentId == studentId &&
                            a.Date.Month == month &&
                            a.Date.Year == year)
                .OrderBy(a => a.Date).ToListAsync();
        }
    }
}
