using Claritycodex.DTOs.Notification;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository notificationRepo;
        private readonly IUserRepository userRepo;
        private readonly IEmailService emailService;
        private readonly IWhatsAppService whatsAppService;
        private readonly INotificationDeliveryRepository deliveryRepo;
        private readonly ILogger<NotificationService> logger;

        public NotificationService(INotificationRepository repository, IUserRepository userRepository,
            IEmailService email, INotificationDeliveryRepository deliveryRepository, IWhatsAppService whatsApp, 
            ILogger<NotificationService> logger)
        {
            notificationRepo = repository;
            userRepo = userRepository;
            emailService = email;
            whatsAppService = whatsApp;
            deliveryRepo = deliveryRepository;
            this.logger = logger;
        }

        public async Task CreateAsync(int userId,string title,string message,string type,string? whatsappTemplateName = null,
                            string? whatsappLanguageCode = null,string[]? whatsappParameters = null, string? idempotencyKey = null)
        {
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
            {
                bool alreadyExists = await notificationRepo.ExistsByIdempotencyKeyAsync(
                    userId, idempotencyKey);

                if (alreadyExists)
                {
                    logger.LogInformation(
                        "Duplicate notification prevented for UserId: {UserId}, Key: {Key}",
                        userId, idempotencyKey);

                    return;
                }
            }
            var user = await userRepo.GetByIdWithContactAsync(userId);

            if (user == null)
                throw new InvalidOperationException("Notification user not found.");

            string? phoneNumber = user.Parent?.Mobileno
                                  ?? user.Staff?.MobileNo;

            bool canSendWhatsApp = user.WhatsAppOptIn &&
                                   !string.IsNullOrWhiteSpace(phoneNumber);

            // Create in-app notification
            var notification = new Notification
            {
                UserId = userId,
                IdempotencyKey = idempotencyKey,
                Title = title,
                Message = message,
                Type = type,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
                
            };

            await notificationRepo.AddAsync(notification);

            // Email delivery record
            var emailDelivery = new NotificationDelivery
            {
                NotificationId = notification.Id,
                Channel = NotificationChannel.Email,
                RecipientAddress = user.Email,
                Status = NotificationDeliveryStatus.Pending,
                AttemptCount = 1,
                LastAttemptAt = DateTime.UtcNow
            };

            await deliveryRepo.AddAsync(emailDelivery);

            // Send Email
            try
            {
                await emailService.SendEmailAsync(user.Email, title, message);

                emailDelivery.Status = NotificationDeliveryStatus.Sent;
                emailDelivery.SentAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Email notification delivery failed for NotificationId: {NotificationId}",
                    notification.Id);

                emailDelivery.Status = NotificationDeliveryStatus.Failed;
                emailDelivery.ErrorMessage =
                    "Email delivery failed. Check application logs.";
                emailDelivery.NextRetryAt = DateTime.UtcNow.AddMinutes(1);
            }

            await deliveryRepo.UpdateAsync(emailDelivery);

            // WhatsApp delivery
            if (canSendWhatsApp &&
                !string.IsNullOrWhiteSpace(whatsappTemplateName) &&
                !string.IsNullOrWhiteSpace(whatsappLanguageCode) &&
                whatsappParameters != null &&
                whatsappParameters.Length > 0)
            {
                var whatsAppDelivery = new NotificationDelivery
                {
                    NotificationId = notification.Id,
                    Channel = NotificationChannel.WhatsApp,
                    RecipientAddress = phoneNumber,
                    TemplateName = whatsappTemplateName,
                    LanguageCode = whatsappLanguageCode,
                    TemplateParametersJson = System.Text.Json.JsonSerializer.Serialize(whatsappParameters),
                    Status = NotificationDeliveryStatus.Pending,
                    AttemptCount = 1,
                    LastAttemptAt = DateTime.UtcNow
                };

                await deliveryRepo.AddAsync(whatsAppDelivery);

                try
                {
                    var providerMessageId =
                        await whatsAppService.SendTemplateMessageAsync(
                            phoneNumber!,
                            whatsappTemplateName,
                            whatsappLanguageCode,
                            whatsappParameters);

                    whatsAppDelivery.ProviderMessageId = providerMessageId;
                    whatsAppDelivery.Status = NotificationDeliveryStatus.Sent;
                    whatsAppDelivery.SentAt = DateTime.UtcNow;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex,
                        "WhatsApp notification delivery failed for NotificationId: {NotificationId}",
                        notification.Id);

                    whatsAppDelivery.Status = NotificationDeliveryStatus.Failed;
                    whatsAppDelivery.ErrorMessage =
                        "WhatsApp delivery failed. Check application logs.";
                    whatsAppDelivery.NextRetryAt = DateTime.UtcNow.AddMinutes(1);
                }

                await deliveryRepo.UpdateAsync(whatsAppDelivery);
            }
        }

        public async Task<List<NotificationResponseDto>> GetMyNotificationsAsync(int userId)
        {
            var notifications = await notificationRepo.GetByUserIdAsync(userId);

            return notifications.Select(n => new NotificationResponseDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            }).ToList();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await notificationRepo.GetUnreadCountAsync(userId);
        }

        public async Task<bool> MarkAsReadAsync(int id, int userId)
        {
            return await notificationRepo.MarkAsReadAsync(id, userId);
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            await notificationRepo.MarkAllAsReadAsync(userId);
        }

        public async Task ProcessPendingRetriesAsync()
        {
            const int maxAttempts = 3;

            var deliveries = await deliveryRepo.GetPendingRetriesAsync(
                DateTime.UtcNow,
                maxAttempts);

            foreach (var delivery in deliveries)
            {
                if (delivery.Notification == null)
                    continue;

                delivery.AttemptCount++;
                delivery.LastAttemptAt = DateTime.UtcNow;

                // Save the attempt before contacting the provider.
                await deliveryRepo.UpdateAsync(delivery);

                try
                {
                    if (delivery.Channel == NotificationChannel.Email)
                    {
                        if (string.IsNullOrWhiteSpace(delivery.RecipientAddress))
                            throw new InvalidOperationException("Email recipient is missing.");

                        await emailService.SendEmailAsync(
                            delivery.RecipientAddress,
                            delivery.Notification.Title,
                            delivery.Notification.Message);
                    }
                    else if (delivery.Channel == NotificationChannel.WhatsApp)
                    {
                        if (string.IsNullOrWhiteSpace(delivery.RecipientAddress) ||
                            string.IsNullOrWhiteSpace(delivery.TemplateName) ||
                            string.IsNullOrWhiteSpace(delivery.LanguageCode) ||
                            string.IsNullOrWhiteSpace(delivery.TemplateParametersJson))
                        {
                            throw new InvalidOperationException(
                                "WhatsApp delivery details are incomplete.");
                        }

                        var parameters =
                            System.Text.Json.JsonSerializer.Deserialize<string[]>(
                                delivery.TemplateParametersJson);

                        if (parameters == null)
                            throw new InvalidOperationException(
                                "WhatsApp template parameters are invalid.");

                        delivery.ProviderMessageId =
                            await whatsAppService.SendTemplateMessageAsync(
                                delivery.RecipientAddress,
                                delivery.TemplateName,
                                delivery.LanguageCode,
                                parameters);
                    }

                    delivery.Status = NotificationDeliveryStatus.Sent;
                    delivery.SentAt = DateTime.UtcNow;
                    delivery.ErrorMessage = null;
                    delivery.NextRetryAt = null;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex,
                        "Notification retry failed. DeliveryId: {DeliveryId}, Attempt: {Attempt}",
                        delivery.Id,
                        delivery.AttemptCount);

                    delivery.Status = NotificationDeliveryStatus.Failed;
                    delivery.ErrorMessage = "Delivery retry failed. Check application logs.";

                    delivery.NextRetryAt = delivery.AttemptCount < maxAttempts
                        ? DateTime.UtcNow.AddMinutes(5)
                        : null;
                }

                await deliveryRepo.UpdateAsync(delivery);
            }
        }
    }
}