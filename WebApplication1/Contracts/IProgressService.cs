using WebApplication1.enums;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Contracts
{
    public interface IProgressService
    {
        Task<UserProgress> GetUserProgressAsync(string userId);
        Task UpdateProgressAsync(string userId, int levelId, int unitId, int lessonId, int slideId);
        Task<ExceptionEnum> CanAccessLessonAsync(string userId, int lessonId);
        Task<decimal> CalculateOverallProgressAsync(string userId);
        Task<bool> IsLessonCompletedAsync(string userId, int lessonId);
        Task<bool> IsUnitCompletedAsync(string userId, int unitId);
        Task<bool> IsLevelCompletedAsync(string userId, int levelId);
        Task UpdateStudyStreakAsync(string userId);
        Task<bool> UpdateLessonProgress(string UserId, int LessonId,int CurrentSlideIndex , bool Answer , bool IsCompleted = false);
        Task<bool> UpdateLessonProgressIndex(string UserId, int LessonId, int CurrentIndex);
        Task<LessonProgress> StartOrRestartLessonAsync(string userId, int lessonId);
        Task<ProgressModel?> GetLessonProgressAsync(string userId, int lessonId);
        Task CompleteLessonAsync(string userId, int lessonId);
    }
}
