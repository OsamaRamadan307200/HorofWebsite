using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.GeneralServices
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly HorofContentContext _context;
        private readonly IUserActivityService _activityService;

        public SubscriptionService(HorofContentContext context, IUserActivityService activityService)
        {
            _context = context;
            _activityService = activityService;
        }

        public async Task<bool> HasAccessToLevelAsync(string userId, int levelId)
        {
            // Check if level requires payment
            var level = await _context.Levels.FindAsync(levelId);
            if (level == null || !level.RequiresPayment)
                return true; // Free level

            // Check for active subscription
            var activeSubscription = await GetActiveSubscriptionAsync(userId, levelId);
            return activeSubscription != null;
        }

        public async Task<bool> HasAccessToLevelAsync(string userId, string levelurl)
        {
            // Check if level requires payment
            var level = await _context.Levels.FirstOrDefaultAsync(x=>x.Url == levelurl);
            if (level == null || !level.RequiresPayment)
                return true; // Free level

            // Check for active subscription
            var activeSubscription = await GetActiveSubscriptionAsync(userId, level.Id);
            return activeSubscription != null;
        }

        public async Task<UserSubscription> GetActiveSubscriptionAsync(string userId, int levelId)
        {
            return await _context.UserSubscriptions
                .Where(s => s.UserId == userId &&
                           s.LevelId == levelId &&
                           s.Status == "active" &&
                           (s.EndDate == null || s.EndDate > DateTime.UtcNow))
                .FirstOrDefaultAsync();
        }

        public async Task<List<UserSubscription>> GetUserSubscriptionsAsync(string userId)
        {
            return await _context.UserSubscriptions
                .Include(s => s.Level)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<UserSubscription> CreateSubscriptionAsync(
            string userId,
            int levelId,
            string paymentId,
            decimal amount,
            SubscriptionType type)
        {
            var subscription = new UserSubscription
            {
                UserId = userId,
                LevelId = levelId,
                PaymentId = paymentId,
                Amount = amount,
                SubscriptionType = type.ToString().ToLower(),
                Status = "active",
                StartDate = DateTime.UtcNow,
                PaymentMethod = "stripe", // Default
                EndDate = CalculateEndDate(type)
            };

            _context.UserSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            // Log the purchase
            await _activityService.LogActivityAsync(
                userId,
                ActivityType.Purchase,
                $"Purchased access to Level {levelId} for ${amount}");

            return subscription;
        }

        public async Task<bool> CancelSubscriptionAsync(int subscriptionId)
        {
            var subscription = await _context.UserSubscriptions.FindAsync(subscriptionId);
            if (subscription == null) return false;

            subscription.Status = "cancelled";
            subscription.CancelledAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsSubscriptionExpiredAsync(int subscriptionId)
        {
            var subscription = await _context.UserSubscriptions.FindAsync(subscriptionId);
            if (subscription == null) return true;

            return subscription.EndDate.HasValue && subscription.EndDate < DateTime.UtcNow;
        }

        public async Task CleanupExpiredSubscriptionsAsync()
        {
            var expiredSubscriptions = await _context.UserSubscriptions
                .Where(s => s.Status == "active" &&
                           s.EndDate.HasValue &&
                           s.EndDate < DateTime.UtcNow)
                .ToListAsync();

            foreach (var subscription in expiredSubscriptions)
            {
                subscription.Status = "expired";
            }

            await _context.SaveChangesAsync();
        }

        private DateTime? CalculateEndDate(SubscriptionType type)
        {
            return type switch
            {
                SubscriptionType.SingleLevel => null, // Lifetime access
                SubscriptionType.Monthly => DateTime.UtcNow.AddMonths(1),
                SubscriptionType.Yearly => DateTime.UtcNow.AddYears(1),
                SubscriptionType.Lifetime => null,
                _ => null
            };
        }
    }
}
