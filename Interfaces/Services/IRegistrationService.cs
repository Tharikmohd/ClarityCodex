using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Registration;
using Claritycodex.Models;

namespace Claritycodex.Interfaces.Services
{
    public interface IRegistrationService
    {
        Task<AuthResponseDto> SubmitRequestAsync(RegistrationRequestDto dto);
        Task<List<PendingRegistrationDto>> GetPendingRequestsAsync();
        Task<AuthResponseDto> ApproveRequestAsync(int adminUserId,ApproveRegistrationDto dto);
        Task<AuthResponseDto> RejectRequestAsync(int adminUserId,RejectRegistrationDto dto);
        Task<RegistrationHistoryResponseDto> GetRegistrationHistoryAsync(RegistrationHistoryQueryDto query);
        Task<AuthResponseDto> ResendApprovalOtpAsync(int adminUserId,int requestId);
    }
}
