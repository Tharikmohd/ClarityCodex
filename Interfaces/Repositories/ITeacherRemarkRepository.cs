using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface ITeacherRemarkRepository
    {
        Task AddAsync(TeacherRemark remark);

        Task<List<TeacherRemark>> GetByStudentAndMonthAsync(int studentId,int month,int year);
    }
}