using Claritycodex.DTOs.Attendance;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Services
{
    public interface IAttendanceService
    {
        Task<AttendanceResponseDto> MarkAttendanceAsync(AttendanceCreateDto dto);
        Task<List<AttendanceDto>> GetAttendanceAsync();
        Task<List<AttendanceDto>> GetAttendanceByStudentCodeAsync(string studentcode);
        Task<List<AttendanceDto>> GetAttendanceByDateAsync(DateOnly date);
        Task<AttendanceDto> GetAttendanceByDateStudentAsync(string studentcode, DateOnly date);
        Task<AttendanceResponseDto> UpdateAttendanceAsync(int id, AttendanceUpdateDto dto);
        Task<AttendanceResponseDto> DeleteAttendanceAsync(int id);
        Task<List<AttendanceDto>> GetAttendanceByParentUserIdAsync(int userid);
    }
}
