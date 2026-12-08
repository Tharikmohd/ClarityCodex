using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Feedback;

namespace Claritycodex.Interfaces.Services
{
    public interface IFeedbackService
    {
        Task<AuthResponseDto> CreateFeedbackAsync(int userid, FeedbackCreateDto dto);

        Task<List<FeedbackDto>> GetAllFeedbackAsync();

        Task<FeedbackDto?> GetFeedbackByIdAsync(int id);

        Task<List<FeedbackDto>> GetMyFeedbackAsync(int userid);

        Task<AuthResponseDto> UpdateFeedbackAsync(int id, FeedbackUpdateDto dto);

        Task<AuthResponseDto> DeleteMyFeedbackAsync(int userid, int id);
        Task<AuthResponseDto> EditFeedbackAsync(int userid, int id, FeedbackEditDto dto);
        Task<FeedbackDto?> GetMyFeedbackByIdAsync(int userid, int id);

    }
}