using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.BillingPortal;
using Stripe.Checkout;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;
using WebApplication1.Models;
using WebApplication1.Service;

namespace WebApplication1.GeneralServices
{
    public class PaymentService : IPaymentService
    {
        private readonly HorofContentContext _context;
        private readonly ISubscriptionService _subscriptionService;
        private readonly IUserActivityService _activityService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            HorofContentContext context,
            ISubscriptionService subscriptionService,
            IUserActivityService activityService,
            IConfiguration configuration,
            ILogger<PaymentService> logger)
        {
            _context = context;
            _subscriptionService = subscriptionService;
            _activityService = activityService;
            _configuration = configuration;
            _logger = logger;

            // Initialize Stripe
            //StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<string> CreatePaymentSessionAsync(string userId, int levelId, SubscriptionType subscriptionType)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                var level = await _context.Levels.FindAsync(levelId);
                var price = await GetLevelPriceAsync(levelId, subscriptionType);

                if (user == null || level == null || price <= 0)
                    throw new ArgumentException("Invalid payment parameters");

                var options = new Stripe.Checkout.SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(price * 100), // Stripe uses cents
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"{level.Name} - {subscriptionType}",
                                Description = level.Description,
                                //Images = new List<string> { level.ImageUrl ?? "" }
                            },
                        },
                        Quantity = 1,
                    },
                },
                    Mode = subscriptionType == SubscriptionType.SingleLevel || subscriptionType == SubscriptionType.Lifetime
                        ? "payment" : "subscription",
                    SuccessUrl = $"{_configuration["App:BaseUrl"]}/Payment/Success?session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{_configuration["App:BaseUrl"]}/Payment/Cancel",
                    CustomerEmail = user.Email,
                    Metadata = new Dictionary<string, string>
                {
                    {"user_id", userId},
                    {"level_id", levelId.ToString()},
                    {"subscription_type", subscriptionType.ToString()}
                }
                };

                var service = new Stripe.Checkout.SessionService();
                var session = await service.CreateAsync(options);

                // Log payment attempt
                await _activityService.LogActivityAsync(
                    userId,
                    ActivityType.Purchase,
                    $"Payment session created for Level {levelId} - {subscriptionType}");

                return session.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment session for user {UserId}, level {LevelId}", userId, levelId);
                throw;
            }
        }

        public async Task<PaymentTransaction> ProcessPaymentSuccessAsync(string sessionId)
        {
            try
            {
                var service = new Stripe.Checkout.SessionService();
                var session = await service.GetAsync(sessionId);

                if (session.PaymentStatus != "paid")
                    throw new InvalidOperationException("Payment was not successful");

                var userId = session.Metadata["user_id"];
                var levelId = int.Parse(session.Metadata["level_id"]);
                var subscriptionType = Enum.Parse<SubscriptionType>(session.Metadata["subscription_type"]);

                // Create payment transaction record
                var transaction = new PaymentTransaction
                {
                    UserId = userId,
                    LevelId = levelId,
                    TransactionId = session.Id,
                    PaymentProvider = "stripe",
                    Amount = session.AmountTotal.Value / 100m, // Convert from cents
                    Currency = session.Currency.ToUpper(),
                    Status = "succeeded",
                    PaymentIntentId = session.PaymentIntentId,
                    CreatedAt = DateTime.UtcNow,
                    ProcessedAt = DateTime.UtcNow
                };

                _context.PaymentTransactions.Add(transaction);

                // Create subscription
                await _subscriptionService.CreateSubscriptionAsync(
                    userId, levelId, session.Id, transaction.Amount, subscriptionType);

                await _context.SaveChangesAsync();

                // Log successful payment
                await _activityService.LogActivityAsync(
                    userId,
                    ActivityType.Purchase,
                    $"Payment successful for Level {levelId} - Amount: ${transaction.Amount}");

                return transaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment success for session {SessionId}", sessionId);
                throw;
            }
        }

        public async Task<bool> ProcessPaymentFailureAsync(string sessionId)
        {
            try
            {
                var service = new Stripe.Checkout.SessionService();
                var session = await service.GetAsync(sessionId);

                var userId = session.Metadata["user_id"];
                var levelId = int.Parse(session.Metadata["level_id"]);

                // Create failed transaction record
                var transaction = new PaymentTransaction
                {
                    UserId = userId,
                    LevelId = levelId,
                    TransactionId = session.Id,
                    PaymentProvider = "stripe",
                    Amount = session.AmountTotal.Value / 100m,
                    Currency = session.Currency.ToUpper(),
                    Status = "failed",
                    CreatedAt = DateTime.UtcNow
                };

                _context.PaymentTransactions.Add(transaction);
                await _context.SaveChangesAsync();

                // Log failed payment
                await _activityService.LogActivityAsync(
                    userId,
                    ActivityType.Purchase,
                    $"Payment failed for Level {levelId} - Session: {sessionId}");

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment failure for session {SessionId}", sessionId);
                return false;
            }
        }

        public async Task<List<PaymentTransaction>> GetUserPaymentHistoryAsync(string userId)
        {
            return await _context.PaymentTransactions
                .Include(pt => pt.Level)
                .Where(pt => pt.UserId == userId)
                .OrderByDescending(pt => pt.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetLevelPriceAsync(int levelId, SubscriptionType subscriptionType)
        {
            var pricing = await _context.LevelPricing
                .Where(lp => lp.LevelId == levelId &&
                            lp.PriceType == GetPriceType(subscriptionType) &&
                            lp.IsActive)
                .FirstOrDefaultAsync();

            if (pricing == null)
            {
                // Fallback to level base price
                var level = await _context.Levels.FindAsync(levelId);
                return level?.Price ?? 0;
            }

            return pricing.DiscountedAmount ?? pricing.Amount;
        }

        public async Task<bool> RefundPaymentAsync(int transactionId, decimal amount)
        {
            try
            {
                var transaction = await _context.PaymentTransactions.FindAsync(transactionId);
                if (transaction == null || transaction.PaymentIntentId == null)
                    return false;

                var refundService = new RefundService();
                var refundOptions = new RefundCreateOptions
                {
                    PaymentIntent = transaction.PaymentIntentId,
                    Amount = (long)(amount * 100) // Convert to cents
                };

                var refund = await refundService.CreateAsync(refundOptions);

                if (refund.Status == "succeeded")
                {
                    transaction.Status = "refunded";
                    await _context.SaveChangesAsync();

                    // Log refund
                    await _activityService.LogActivityAsync(
                        transaction.UserId,
                        ActivityType.Purchase,
                        $"Refund processed for transaction {transactionId} - Amount: ${amount}");

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing refund for transaction {TransactionId}", transactionId);
                return false;
            }
        }

        private string GetPriceType(SubscriptionType subscriptionType)
        {
            return subscriptionType switch
            {
                SubscriptionType.SingleLevel => "one_time",
                SubscriptionType.Lifetime => "one_time",
                SubscriptionType.Monthly => "subscription",
                SubscriptionType.Yearly => "subscription",
                _ => "one_time"
            };
        }
    }

}
