using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IStudentRepository
    {
        Task AddAsync(Student student);

        Task<Student?> GetByStudentcodeAsync(string studentcode);

        Task<Student?> GetByStudentid(int id);
        Task UpdateAsync(Student student);


        Task<bool> DeleteStudent(string studentcode);

        Task<List<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentWithUserAsync(string studentcode);


        Task<List<Student>> GetStudentsByStaffUserIdAsync(int userId);

        Task<Student?> GetStudentByCodeForStaffAsync(string studentcode, int userId);

        Task<bool> DeleteStudentForStaffAsync(string studentcode, int userId);

        Task<Student?> GetStudentWithUserForStaffAsync(string studentcode, int userId);
        Task<List<Student>> GetStudentsByClassWithParentsAsync(string className);
        Task<Student?> GetStudentByIdForStaffAsync(int studentId, int userId);
        Task<Student?> GetStudentWithParentsByIdAsync(int studentId);
        Task<Student?> GetStudentByIdForParentAsync(int studentId, int userId);


    }
}