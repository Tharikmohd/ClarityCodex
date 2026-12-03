using Claritycodex.DTOs.Student;

namespace Claritycodex.Interfaces.Services
{
    public interface IStudentService
    {
        Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto dto);

        Task<StudentResponseDto> DeleteStudentAsync(string studentcode);

        Task<StudentResponseDto> GetStudentAsync();

        Task<StudentResponseDto> GetStudentByCodeAsync(string studentcode);
        Task<StudentResponseDto> UpdateStudentStatusAsync(string studentcode, StudentStatusDto dto);
    }
}