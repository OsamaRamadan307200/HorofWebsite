using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IProgressService _progressService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly HorofContentContext _context;

        public DashboardController(
            IProgressService progressService,
            ISubscriptionService subscriptionService,
            HorofContentContext context)
        {
            _progressService = progressService;
            _subscriptionService = subscriptionService;
            _context = context;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var progress = await _progressService.GetUserProgressAsync(userId);
            var subscriptions = await _subscriptionService.GetUserSubscriptionsAsync(userId);

            var levels = await _context.Levels
                .Where(l => l.IsActive)
                .OrderBy(l => l.Position)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                Progress = progress,
                Subscriptions = subscriptions,
                AvailableLevels = levels
            };

            return View(viewModel);
        }
    }
}
