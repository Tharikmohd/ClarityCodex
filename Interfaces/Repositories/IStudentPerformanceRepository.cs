using Claritycodex.DTOs.TestResults;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Repositories
{
    public interface IStudentPerformanceRepository
    {
        Task<List<TestResults>> GetResultsByStudentCodeAsync(string studentcode);
        Task<bool> IsStudentLinkedToParentAsync(int userid, string studentcode);
    }
}
