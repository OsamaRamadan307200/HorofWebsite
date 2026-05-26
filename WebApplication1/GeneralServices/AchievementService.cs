using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;

namespace WebApplication1.GeneralServices
{
    public class AchievementService : IAchievementService
    {
        private readonly HorofContentContext _context;
        private readonly IProgressService _progressService;

        public AchievementService(HorofContentContext context, IProgressService progressService)
        {
            _context = context;
            _progressService = progressService;
        }

        public async Task CheckAndAwardAchievementsAsync(string userId)
        {
            var achievements = await _context.Achievements
                .Where(a => a.IsActive)
                .ToListAsync();

            var userAchievements = await _context.UserAchievements
                .Where(ua => ua.UserId == userId)
                .Select(ua => ua.AchievementId)
                .ToListAsync();

            var progress = await _progressService.GetUserProgressAsync(userId);

            foreach (var achievement in achievements.Where(a => !userAchievements.Contains(a.Id)))
            {
                bool shouldAward = achievement.RequirementType switch
                {
                    "lesson_complete" => await CheckLessonCompletionAsync(userId, achievement.RequirementValue),
                    "level_complete" => await CheckLevelCompletionAsync(userId, achievement.RequirementValue),
                    "streak" => progress.StudyStreak >= achievement.RequirementValue,
                    "score" => await CheckScoreAchievementAsync(userId, achievement.RequirementValue),
                    _ => false
                };

                if (shouldAward)
                {
                    await AwardAchievementAsync(userId, achievement.Id);
                }
            }
        }

        public async Task<List<UserAchievement>> GetUserAchievementsAsync(string userId)
        {
            return await _context.UserAchievements
                .Include(ua => ua.Achievement)
                .Where(ua => ua.UserId == userId)
                .OrderByDescending(ua => ua.EarnedAt)
                .ToListAsync();
        }

        public async Task<bool> AwardAchievementAsync(string userId, int achievementId)
        {
            var existingAchievement = await _context.UserAchievements
                .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AchievementId == achievementId);

            if (existingAchievement != null) return false;

            var userAchievement = new UserAchievement
            {
                UserId = userId,
                AchievementId = achievementId,
                EarnedAt = DateTime.UtcNow
            };

            _context.UserAchievements.Add(userAchievement);
            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<bool> CheckLessonCompletionAsync(string userId, int requiredCount)
        {
            var completedLessons = await _context.UserSlideProgress
                .Where(usp => usp.UserId == userId && usp.IsCompleted)
                .Select(usp => usp.Slide.LessonId)
                .Distinct()
                .CountAsync();

            return completedLessons >= requiredCount;
        }

        private async Task<bool> CheckLevelCompletionAsync(string userId, int requiredCount)
        {
            // Implementation for level completion check
            return false; // Placeholder
        }

        private async Task<bool> CheckScoreAchievementAsync(string userId, int requiredScore)
        {
            var bestScore = await _context.UserSlideProgress
                .Where(usp => usp.UserId == userId)
                .MaxAsync(usp => (int?)usp.BestScore) ?? 0;

            return bestScore >= requiredScore;
        }
    }
}
