using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.Contracts.GeneralServices
{
    public interface ISubscriptionService
    {
        Task<bool> HasAccessToLevelAsync(string userId, int levelId);
        Task<bool> HasAccessToLevelAsync(string userId, string levelurl);

        Task<UserSubscription> GetActiveSubscriptionAsync(string userId, int levelId);
        Task<List<UserSubscription>> GetUserSubscriptionsAsync(string userId);
        Task<UserSubscription> CreateSubscriptionAsync(string userId, int levelId, string paymentId, decimal amount, SubscriptionType type);
        Task<bool> CancelSubscriptionAsync(int subscriptionId);
        Task<bool> IsSubscriptionExpiredAsync(int subscriptionId);
        Task CleanupExpiredSubscriptionsAsync();
    }
}
