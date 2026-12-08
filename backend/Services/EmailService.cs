using Claritycodex.Interfaces.Services;
using System.Net;
using System.Net.Mail;

namespace Claritycodex.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration config)
        {
            configuration = config;
        }

        public async Task SendEmailAsync(string toEmail,string subject,string body)
        {
            var senderEmail = Environment.GetEnvironmentVariable("EMAIL_SENDER");
            var appPassword = Environment.GetEnvironmentVariable("EMAIL_APP_PASSWORD");

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                throw new InvalidOperationException(
                    "Email configuration is missing.");
            }

            using var message = new MailMessage();

            message.From = new MailAddress(senderEmail);
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(senderEmail, appPassword),
                EnableSsl = true
            };

            await smtp.SendMailAsync(message);
        }
    }
}