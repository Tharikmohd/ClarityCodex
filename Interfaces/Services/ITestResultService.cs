using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.TestResults;

namespace Claritycodex.Interfaces.Services
{
    public interface ITestResultService
    {
        Task<AuthResponseDto> AddResultAsync(TestResultCreateDto dto);

        Task<List<TestResultDto>> GetAllResultsAsync();

        Task<TestResultDto?> GetResultByIdAsync(int id);

        Task<List<TestResultDto>> GetResultsByStudentCodeAsync(string studentcode);

        Task<List<TestResultDto>> GetResultsByTestCodeAsync(string testcode);

        Task<AuthResponseDto> UpdateResultAsync(int id, TestResultCreateDto dto);

        Task<AuthResponseDto> DeleteResultAsync(int id);
        Task<List<TestResultDto>> GetResultsByParentUserIdAsync(int userid);
    }
}