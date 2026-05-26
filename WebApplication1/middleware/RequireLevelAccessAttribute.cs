using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApplication1.enums;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.middleware
{
    public class RequireLevelAccessAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (!user.Identity.IsAuthenticated)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            //var dbContext = context.HttpContext.RequestServices.GetRequiredService<HorofContentContext>();
            var subscriptionService = context.HttpContext.RequestServices.GetRequiredService<ISubscriptionService>();
            var activityService = context.HttpContext.RequestServices.GetRequiredService<IUserActivityService>();

            // Get level ID from route or query parameters
            var levelId = GetLevelIdFromRequest(context);

            if (! string.IsNullOrEmpty( levelId))
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!subscriptionService.HasAccessToLevelAsync(userId, levelId).Result)
                {
                    // Log unauthorized access attempt
                    activityService.LogActivityAsync(userId, ActivityType.AccessLevel,
                        $"Unauthorized access attempt to Level {levelId}",
                        context.HttpContext.Connection.RemoteIpAddress?.ToString(),
                        context.HttpContext.Request.Headers["User-Agent"]).Wait();

                    context.Result = new RedirectToActionResult("UpgradeRequired", "Payment",
                        new { levelurl = levelId });
                    return;
                }
            }
        }

        private string? GetLevelIdFromRequest(AuthorizationFilterContext context)
        {
            // Try to get levelId from route data
            if (context.RouteData.Values.TryGetValue("url", out var levelIdValue))
            {
                //if (int.TryParse(levelIdValue?.ToString(), out var levelId))
                    return levelIdValue.ToString();
            }

            // Try to get from query parameters
            if (context.HttpContext.Request.Query.TryGetValue("levelId", out var queryLevelId))
            {
                //if (int.TryParse(queryLevelId.FirstOrDefault(), out var levelId))
                    return queryLevelId.ToString();
            }

            // Try to infer from lesson or unit ID
            return InferLevelFromOtherIds(context).ToString();
        }

        private int? InferLevelFromOtherIds(AuthorizationFilterContext context)
        {
            var dbContext = context.HttpContext.RequestServices.GetRequiredService<HorofContentContext>();

            // Try to get from lessonId
            if (context.RouteData.Values.TryGetValue("lessonId", out var lessonIdValue))
            {
                if (int.TryParse(lessonIdValue?.ToString(), out var lessonId))
                {
                    var lesson = dbContext.Lessons
                        .Include(l => l.Unit)
                        .ThenInclude(u => u.Level)
                        .FirstOrDefault(l => l.Id == lessonId);

                    return lesson?.Unit?.Level?.Id;
                }
            }

            // Try to get from unitId
            if (context.RouteData.Values.TryGetValue("unitId", out var unitIdValue))
            {
                if (int.TryParse(unitIdValue?.ToString(), out var unitId))
                {
                    var unit = dbContext.Units
                        .Include(u => u.Level)
                        .FirstOrDefault(u => u.Id == unitId);

                    return unit?.Level?.Id;
                }
            }

            return null;
        }
    }
}
