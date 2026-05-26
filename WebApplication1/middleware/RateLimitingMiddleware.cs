using WebApplication1.BackgroundServices;

namespace WebApplication1.middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly RateLimitingService _rateLimitingService;
        private readonly IConfiguration _configuration;

        public RateLimitingMiddleware(RequestDelegate next, RateLimitingService rateLimitingService, IConfiguration configuration)
        {
            _next = next;
            _rateLimitingService = rateLimitingService;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (_configuration.GetValue<bool>("Security:EnableRateLimiting"))
            {
                var clientIp = context.Connection.RemoteIpAddress?.ToString();
                var maxRequests = _configuration.GetValue<int>("Security:RateLimitPerMinute");

                if (!string.IsNullOrEmpty(clientIp) && _rateLimitingService.IsRateLimited(clientIp, maxRequests))
                {
                    context.Response.StatusCode = 429; // Too Many Requests
                    await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
                    return;
                }
            }

            await _next(context);
        }
    }
}
