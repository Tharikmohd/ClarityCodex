using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Test;

namespace Claritycodex.Interfaces.Services
{
    public interface ITestService
    {
        Task<AuthResponseDto> CreateTestAsync(TestCreateDto dto);
        Task <List<TestDto>>GetAllTestAsync();
        Task <TestDto?>GetTestByIdAsync(int id);
        Task <TestDto> GetTestByTestcodeAsync(string testcode);
        Task<AuthResponseDto> UpdateTestAsync(int id, TestCreateDto dto);
        Task<AuthResponseDto> DeleteTestAsync(int id);
    }
}
