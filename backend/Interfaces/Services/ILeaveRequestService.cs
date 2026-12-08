using Claritycodex.DTOs.LeaveRequest;

namespace Claritycodex.Interfaces.Services
{
    public interface ILeaveRequestService
    {
        Task<LeaveRequestResponseDto> CreateLeaveRequestAsync(int userid, LeaveRequestCreateDto dto);

        Task<List<LeaveRequestDto>> GetAllLeaveRequestsAsync();

        Task<List<LeaveRequestDto>> GetMyLeaveRequestsAsync(int userid);

        Task<LeaveRequestResponseDto> ReviewLeaveRequestAsync(int id, LeaveRequestReviewDto dto);
        Task<LeaveRequestResponseDto> CancelLeaveRequestAsync(int userid, int id);
    }
}