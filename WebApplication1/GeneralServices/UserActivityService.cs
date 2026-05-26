using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.GeneralServices
{
    public class UserActivityService : IUserActivityService
    {
        private readonly HorofContentContext _context;

        public UserActivityService(HorofContentContext context)
        {
            _context = context;
        }

        public async Task LogActivityAsync(
            string userId,
            ActivityType activityType,
            string description,
            string ipAddress = null,
            string userAgent = null)
        {
            var activity = new UserActivityLog
            {
                UserId = userId,
                ActivityType = activityType.ToString(),
                Description = description,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Timestamp = DateTime.UtcNow
            };

            _context.UserActivityLogs.Add(activity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<UserActivityLog>> GetUserActivitiesAsync(string userId, int pageSize = 50)
        {
            return await _context.UserActivityLogs
                .Where(al => al.UserId == userId)
                .OrderByDescending(al => al.Timestamp)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<UserActivityLog>> GetSuspiciousActivitiesAsync()
        {
            // Find activities that might indicate suspicious behavior
            var suspiciousActivities = new List<UserActivityLog>();

            // Multiple failed login attempts
            var failedLogins = await _context.UserActivityLogs
                .Where(al => al.ActivityType == "Login" &&
                            al.Description.Contains("failed") &&
                            al.Timestamp > DateTime.UtcNow.AddHours(-1))
                .GroupBy(al => new { al.UserId, al.IpAddress })
                .Where(g => g.Count() > 5)
                .SelectMany(g => g.OrderByDescending(al => al.Timestamp))
                .ToListAsync();

            suspiciousActivities.AddRange(failedLogins);

            // Unauthorized access attempts
            var unauthorizedAccess = await _context.UserActivityLogs
                .Where(al => al.ActivityType == "AccessLevel" &&
                            al.Description.Contains("Unauthorized") &&
                            al.Timestamp > DateTime.UtcNow.AddDays(-1))
                .OrderByDescending(al => al.Timestamp)
                .ToListAsync();

            suspiciousActivities.AddRange(unauthorizedAccess);

            return suspiciousActivities.OrderByDescending(al => al.Timestamp).ToList();
        }
    }
}
