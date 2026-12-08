using Claritycodex.DTOs.Chatbot;

namespace Claritycodex.Interfaces.Services
{
    public interface IChatbotService
    {
        Task<ChatResponseDto> GetResponseAsync(int userId,string message, int? studentId);
    }
}