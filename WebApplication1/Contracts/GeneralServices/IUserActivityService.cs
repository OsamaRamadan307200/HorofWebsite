using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.Contracts.GeneralServices
{
    public interface IUserActivityService
    {
        Task LogActivityAsync(string userId, ActivityType activityType, string description, string ipAddress = null, string userAgent = null);
        Task<List<UserActivityLog>> GetUserActivitiesAsync(string userId, int pageSize = 50);
        Task<List<UserActivityLog>> GetSuspiciousActivitiesAsync();
    }
}
