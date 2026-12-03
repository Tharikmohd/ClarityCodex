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

    }
}