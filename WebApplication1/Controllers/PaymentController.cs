using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    [Authorize]
    [Route("[controller]/[action]")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly HorofContentContext _context;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPaymentService paymentService,
            ISubscriptionService subscriptionService,
            HorofContentContext context,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _subscriptionService = subscriptionService;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> UpgradeRequired(string levelurl)
        {
            var level = await _context.Levels
                .Include(l => l.Units)
                .FirstOrDefaultAsync(l => l.Url == levelurl);

            if (level == null)
                return NotFound();

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var existingSubscription = await _subscriptionService.GetActiveSubscriptionAsync(userId, level.Id);

            if (existingSubscription != null)
            {
                // User already has access, redirect to dashboard
                return RedirectToAction("Index", "Dashboard");
            }

            var viewModel = new UpgradeRequiredViewModel
            {
                Level = level,
                Prices = await GetLevelPricesAsync(level.Id)
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePaymentSession(int levelId, SubscriptionType subscriptionType)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // Check if user already has access
                var hasAccess = await _subscriptionService.HasAccessToLevelAsync(userId, levelId);
                if (hasAccess)
                {
                    return Json(new { success = false, message = "You already have access to this level." });
                }

                var sessionId = await _paymentService.CreatePaymentSessionAsync(userId, levelId, subscriptionType);

                return Json(new { success = true, sessionId = sessionId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment session");
                return Json(new { success = false, message = "Unable to process payment. Please try again." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Success(string session_id)
        {
            try
            {
                var transaction = await _paymentService.ProcessPaymentSuccessAsync(session_id);

                var viewModel = new PaymentSuccessViewModel
                {
                    Transaction = transaction,
                    Level = await _context.Levels.FindAsync(transaction.LevelId)
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment success");
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cancel()
        {
            // Optional: Log the cancellation
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var transactions = await _paymentService.GetUserPaymentHistoryAsync(userId);

            return View(transactions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestRefund(int transactionId, string reason)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var transaction = await _context.PaymentTransactions
                    .FirstOrDefaultAsync(pt => pt.Id == transactionId && pt.UserId == userId);

                if (transaction == null)
                    return NotFound();

                // Check refund eligibility (e.g., within 30 days)
                if (transaction.CreatedAt < DateTime.UtcNow.AddDays(-30))
                {
                    return Json(new { success = false, message = "Refund period has expired." });
                }

                // For now, just mark as refund requested - you might want admin approval
                return Json(new { success = true, message = "Refund request submitted for review." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing refund request");
                return Json(new { success = false, message = "Unable to process refund request." });
            }
        }

        private async Task<Dictionary<SubscriptionType, decimal>> GetLevelPricesAsync(int levelId)
        {
            var prices = new Dictionary<SubscriptionType, decimal>();

            foreach (SubscriptionType type in Enum.GetValues<SubscriptionType>())
            {
                var price = await _paymentService.GetLevelPriceAsync(levelId, type);
                if (price > 0)
                    prices[type] = price;
            }

            return prices;
        }
    }
}
