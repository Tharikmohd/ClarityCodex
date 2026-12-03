using Claritycodex.DTOs.Parent;

namespace Claritycodex.Interfaces.Services
{
    public interface IParentService
    {
        Task<ParentResponseDto> RegisterParentAsync(ParentRegistrationDto dto);
        Task<ParentResponseDto> UpdateParentAsync(string parentcode, ParentUpdateDto dto);
        Task<ParentResponseDto> UpdateParentStatusAsync(string parentcode, ParentStatusUpdateDto dto);

        Task<ParentResponseDto> DeleteParentAsync(string parentcode);

        Task<ParentResponseDto> GetParentAsync();

    }
}
