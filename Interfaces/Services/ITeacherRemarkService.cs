using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.TeacherRemark;

namespace Claritycodex.Interfaces.Services
{
    public interface ITeacherRemarkService
    {
        Task<AuthResponseDto> CreateRemarkAsync(int userId,string role, TeacherRemarkCreateDto dto);

        Task<List<TeacherRemarkDto>> GetByStudentAndMonthAsync(int userid,string role, int studentId, int month, int year);
    }
}