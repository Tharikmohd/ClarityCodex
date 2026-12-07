using Claritycodex.Interfaces.Services;

namespace Claritycodex.Services
{
    public class NotificationRetryWorker : BackgroundService
    {
        private readonly IServiceScopeFactory scopeFactory;
        private readonly ILogger<NotificationRetryWorker> logger;

        public NotificationRetryWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationRetryWorker> logger)
        {
            this.scopeFactory = scopeFactory;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            logger.LogInformation("Notification retry worker started.");

            using var timer = new PeriodicTimer(
                TimeSpan.FromMinutes(1));

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = scopeFactory.CreateScope();

                    var notificationService =
                        scope.ServiceProvider
                            .GetRequiredService<INotificationService>();

                    await notificationService.ProcessPendingRetriesAsync();
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex,
                        "Error occurred while processing notification retries.");
                }

                try
                {
                    if (!await timer.WaitForNextTickAsync(stoppingToken))
                        break;
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            logger.LogInformation("Notification retry worker stopped.");
        }
    }
}