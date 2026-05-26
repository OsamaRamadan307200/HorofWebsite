using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.Contracts.GeneralServices
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentSessionAsync(string userId, int levelId, SubscriptionType subscriptionType);
        Task<PaymentTransaction> ProcessPaymentSuccessAsync(string sessionId);
        Task<bool> ProcessPaymentFailureAsync(string sessionId);
        Task<List<PaymentTransaction>> GetUserPaymentHistoryAsync(string userId);
        Task<decimal> GetLevelPriceAsync(int levelId, SubscriptionType subscriptionType);
        Task<bool> RefundPaymentAsync(int transactionId, decimal amount);
    }
}
