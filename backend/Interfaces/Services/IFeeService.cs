using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Fee;

namespace Claritycodex.Interfaces.Services
{
    public interface IFeeService
    {
        Task<AuthResponseDto> CreateAsync(FeeCreateDto dto);
        Task<List<FeeDto>> GetAllAsync();
        Task<FeeDto?> GetFeeByIdAsync(int id);
        Task<List<FeeDto>> GetFeeByStudentcode(string studentcode);
        Task<AuthResponseDto> UpdateFeeAsync(int id, FeeCreateDto dto);
        Task<AuthResponseDto> DeleteFeeAsync(int id);
        Task<List<FeeDto>> GetFeeByParentUserIdAsync(int userid);
        Task<List<FeeDto>> GetFeeByParentByStdCodeAsync(int userid, string studentcode);
    }
}
