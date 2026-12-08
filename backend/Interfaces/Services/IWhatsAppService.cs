namespace Claritycodex.Interfaces.Services
{
    public interface IWhatsAppService
    {
        Task<string?> SendTextMessageAsync(string toPhoneNumber,string message);
        Task<string?> SendTemplateMessageAsync(string toPhoneNumber,string templateName,string languageCode,
                                                                 params string[] parameters);
    }
}