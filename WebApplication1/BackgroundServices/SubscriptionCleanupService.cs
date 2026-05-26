using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;

namespace WebApplication1.BackgroundServices
{
    public class SubscriptionCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SubscriptionCleanupService> _logger;

        public SubscriptionCleanupService(IServiceProvider serviceProvider, ILogger<SubscriptionCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupExpiredSubscriptions();
                    await CleanupOldActivityLogs();
                    await SendReminders();

                    // Run every hour
                    await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in SubscriptionCleanupService");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        private async Task CleanupExpiredSubscriptions()
        {
            using var scope = _serviceProvider.CreateScope();
            var subscriptionService = scope.ServiceProvider.GetRequiredService<ISubscriptionService>();

            await subscriptionService.CleanupExpiredSubscriptionsAsync();
            _logger.LogInformation("Expired subscriptions cleanup completed");
        }

        private async Task CleanupOldActivityLogs()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HorofContentContext>();

            var cutoffDate = DateTime.UtcNow.AddDays(-30); // Keep 90 days of logs
            var oldLogs = context.UserActivityLogs.Where(log => log.Timestamp < cutoffDate);

            context.UserActivityLogs.RemoveRange(oldLogs);
            await context.SaveChangesAsync();

            _logger.LogInformation("Old activity logs cleanup completed");
        }

        private async Task SendReminders()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HorofContentContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            // Find users who haven't logged in for 7 days
            var reminderDate = DateTime.UtcNow.AddDays(-7);
            var usersToRemind = await context.Users
                .Where(u => u.IsActive &&
                           u.LastLoginAt.HasValue &&
                           u.LastLoginAt < reminderDate &&
                           !u.ActivityLogs.Any(log => log.Timestamp > reminderDate))
                .ToListAsync();

            foreach (var user in usersToRemind)
            {
                try
                {
                    var daysSince = (int)(DateTime.UtcNow - user.LastLoginAt.Value).TotalDays;
                    await emailService.SendReminderEmailAsync(user.Email, user.FirstName, daysSince);

                    // Throttle to avoid overwhelming email service
                    await Task.Delay(1000);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send reminder email to user {UserId}", user.Id);
                }
            }

            _logger.LogInformation("Reminder emails sent to {Count} users", usersToRemind.Count);
        }
    }
}
