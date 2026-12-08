using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IAttendanceRepository
    {
        Task<Student?> GetStudentByCodeAsync(string studentcode);
        Task<bool> IsAttendanceExistsAsync(int studentid, DateOnly date);
        Task AddAsync(Attendance attendance);
        Task<List<Attendance>> GetAllAsync();
        Task<List<Attendance>> GetAttendanceByStudentCodeAsync(string studentcode);
        Task<List<Attendance>> GetAttendanceByDateAsync(DateOnly date);
        Task<Attendance?> GetAttendanceByStudentCodeAndDateAsync(string studentcode, DateOnly date);
        Task<Attendance?> GetAttendanceByIdAsync(int id);

        Task UpdateAsync(Attendance attendance);
        Task DeleteAsync(Attendance attendance);
        Task<List<Attendance>> GetAttendanceByParentUserIdAsync(int userid);
        Task<List<Attendance>> GetAttendanceByStudentAndMonthAsync(int studentId,int month,int year);
    }
}
