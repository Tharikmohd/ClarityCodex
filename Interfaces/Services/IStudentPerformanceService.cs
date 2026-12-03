using Claritycodex.DTOs;
using Claritycodex.DTOs.StudentPerformance;

namespace Claritycodex.Interfaces.Services
{
    public interface IStudentPerformanceService
    {
        Task<StudentPerformanceDto?> GetStudentPerformanceAsync(int userid, string studentcode);


    }
}
