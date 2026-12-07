
using Claritycodex.Interfaces.Services;
using Google.GenAI;

namespace Claritycodex.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly Client geminiClient;
        private readonly ILogger<GeminiService> logger;

        public GeminiService(ILogger<GeminiService> logger)
        {
            this.logger = logger;

            var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException(
                    "Gemini API key is missing from environment variables.");
            }

            geminiClient = new Client(apiKey: apiKey);
        }

        public async Task<string> GenerateResponseAsync(string prompt)
        {
            try
            {
                var response = await geminiClient.Models.GenerateContentAsync(
                    model: "gemini-3.5-flash-lite",
                    contents: prompt
                );

                var reply = response.Candidates?
                    .FirstOrDefault()?
                    .Content?
                    .Parts?
                    .FirstOrDefault()?
                    .Text;

                if (string.IsNullOrWhiteSpace(reply))
                {
                    throw new InvalidOperationException(
                        "Gemini returned an empty response.");
                }

                return reply;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gemini response generation failed.");

                throw new InvalidOperationException(
                    "Unable to generate a chatbot response. Please try again later.");
            }
        }
    }
}
