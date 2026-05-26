using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;

namespace WebApplication1.middleware
{
    public class SecurityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecurityMiddleware> _logger;

        public SecurityMiddleware(RequestDelegate next, ILogger<SecurityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IUserActivityService activityService)
        {
          
            // Log user activity for authenticated users
            if (context.User.Identity.IsAuthenticated)
            {
                var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var activity = $"{context.Request.Method} {context.Request.Path}";

                try
                {
                    await activityService.LogActivityAsync(
                        userId,
                        ActivityType.AccessLevel, // You can create more specific activity types
                        activity,
                        context.Connection.RemoteIpAddress?.ToString(),
                        context.Request.Headers["User-Agent"]);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to log user activity");
                }
            }

            await _next(context);
        }
    }
}
