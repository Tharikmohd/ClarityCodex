namespace Claritycodex.Interfaces.Services
{
    public interface IGeminiService
    {
        Task<string> GenerateResponseAsync(string prompt);
    }
}