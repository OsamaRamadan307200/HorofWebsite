using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;

namespace WebApplication1.BackgroundServices
{
    public class AchievementProcessingService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AchievementProcessingService> _logger;

        public AchievementProcessingService(IServiceProvider serviceProvider, ILogger<AchievementProcessingService> logger)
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
                    await ProcessAchievements();

                    // Run every 30 minutes
                    await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in AchievementProcessingService");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        private async Task ProcessAchievements()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HorofContentContext>();
            var achievementService = scope.ServiceProvider.GetRequiredService<IAchievementService>();

            // Get users who have been active in the last 24 hours
            var cutoffDate = DateTime.UtcNow.AddHours(-24);
            var activeUserIds = await context.UserActivityLogs
                .Where(log => log.Timestamp > cutoffDate)
                .Select(log => log.UserId)
                .Distinct()
                .ToListAsync();

            foreach (var userId in activeUserIds)
            {
                if (userId != null)
                {
                    try
                    {
                        await achievementService.CheckAndAwardAchievementsAsync(userId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process achievements for user {UserId}", userId);
                    }
                }
            }

            _logger.LogInformation("Achievement processing completed for {Count} users", activeUserIds.Count);
        }
    }
}
