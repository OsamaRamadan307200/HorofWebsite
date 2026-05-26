using WebApplication1.Models;

namespace WebApplication1.Contracts.GeneralServices
{
    public interface IAchievementService
    {
        Task CheckAndAwardAchievementsAsync(string userId);
        Task<List<UserAchievement>> GetUserAchievementsAsync(string userId);
        Task<bool> AwardAchievementAsync(string userId, int achievementId);
    }
}
