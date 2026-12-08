using Claritycodex.DTOs.Staff;

namespace Claritycodex.Interfaces.Services
{
    public interface IStaffService
    {
        Task<StaffResponseDto> RegisterStaffAsync(StaffCreateDto dto);

        Task<StaffResponseDto> GetAllStaffAsync();

        Task<StaffResponseDto> GetStaffByCodeAsync(string staffcode);
        Task<StaffResponseDto> UpdateStaffAsync(string staffcode, StaffUpdateDto dto);
        Task<StaffResponseDto> UpdateStaffStatusAsync(string staffcode, StaffStatusUpdateDto dto);
        Task<StaffResponseDto> DeleteStaffAsync(string staffcode);
    }
}