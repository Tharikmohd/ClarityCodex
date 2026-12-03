
using Claritycodex.DTOs.Student;

namespace Claritycodex.Interfaces.Services
{
    public interface IStudentService
    {
        Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto dto);

        Task<StudentResponseDto> DeleteStudentAsync(string studentcode, int userId, bool isAdmin);

        Task<StudentResponseDto> GetStudentAsync(int userId, bool isAdmin);

        Task<StudentResponseDto> GetStudentByCodeAsync(string studentcode, int userId, bool isAdmin);

        Task<StudentResponseDto> UpdateStudentStatusAsync(string studentcode, StudentStatusDto dto, int userId, bool isAdmin);
    }
}
