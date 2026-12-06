using Claritycodex.Interfaces.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Claritycodex.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public WhatsAppService(IHttpClientFactory httpClientFactory,IConfiguration config)
        {
            httpClient = httpClientFactory.CreateClient();
            configuration = config;
        }

        public async Task<string?> SendTextMessageAsync(string toPhoneNumber,string message)
        {
            var accessToken = Environment.GetEnvironmentVariable("WHATSAPP_ACCESS_TOKEN");

            var phoneNumberId = Environment.GetEnvironmentVariable("WHATSAPP_PHONE_NUMBER_ID");

            var apiVersion = Environment.GetEnvironmentVariable("WHATSAPP_API_VERSION");

            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(phoneNumberId) ||
                                            string.IsNullOrWhiteSpace(apiVersion))
            {
                throw new InvalidOperationException("WhatsApp configuration is missing.");
            }

            var url = $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/messages";

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var requestBody = new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = toPhoneNumber,
                type = "text",
                text = new
                {
                    preview_url = false,
                    body = message
                }
            };

            var response = await httpClient.PostAsJsonAsync(url, requestBody);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"WhatsApp API failed: {responseContent}");
            }

            using var document = JsonDocument.Parse(responseContent);

            if (document.RootElement.TryGetProperty("messages", out var messages) &&
                                                messages.GetArrayLength() > 0)
            {
                return messages[0].GetProperty("id").GetString();
            }

            return null;
        }
        public async Task<string?> SendTemplateMessageAsync(string toPhoneNumber,string templateName,string languageCode,
                                                                                         params string[] parameters)
        {
            var accessToken = Environment.GetEnvironmentVariable("WHATSAPP_ACCESS_TOKEN");

            var phoneNumberId = Environment.GetEnvironmentVariable("WHATSAPP_PHONE_NUMBER_ID");

            var apiVersion =Environment.GetEnvironmentVariable("WHATSAPP_API_VERSION");

            if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(phoneNumberId) ||
                                                string.IsNullOrWhiteSpace(apiVersion))
            {
                throw new InvalidOperationException("WhatsApp configuration is missing.");
            }

            var url = $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/messages";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            request.Content = JsonContent.Create(new
            {
                messaging_product = "whatsapp",
                to = toPhoneNumber,
                type = "template",
                template = new
                {
                    name = templateName,
                    language = new
                    {
                        code = languageCode
                    },
                    components = new[]
                    {
                        new
                        {
                            type = "body",
                            parameters = parameters.Select(p => new
                            {
                                type = "text",
                                text = p
                            }).ToArray()
                        }
                    }
                }
            });

            var response = await httpClient.SendAsync(request);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"WhatsApp template API failed: {responseContent}");
            }

            using var document = JsonDocument.Parse(responseContent);

            if (document.RootElement.TryGetProperty("messages", out var messages) && messages.GetArrayLength() > 0)
            {
                return messages[0].GetProperty("id").GetString();
            }

            return null;
        }
    }
}