using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.enums;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Service
{
    public class ProgressService : IProgressService
    {
        private readonly HorofContentContext _context;
        private readonly ISubscriptionService _subscriptionService;

        public ProgressService(HorofContentContext context, ISubscriptionService subscriptionService)
        {
            _context = context;
            _subscriptionService = subscriptionService;
        }

        public async Task<UserProgress> GetUserProgressAsync(string userId)
        {
            var progress = await _context.UserProgress
                .Include(up => up.Level)
                .Include(up => up.Unit)
                .Include(up => up.Lesson)
                .Include(up => up.Slide)
                .FirstOrDefaultAsync(up => up.UserId == userId);

            return progress;
        }

        public async Task UpdateProgressAsync(string userId, int levelId, int unitId, int lessonId, int slideId)
        {
            var progress = await GetUserProgressAsync(userId);

            progress.LevelId = levelId;
            progress.UnitId = unitId;
            progress.LessonId = lessonId;
            progress.SlideId = slideId;
            progress.LastAccessedAt = DateTime.UtcNow;

            // Update numeric positions for easier comparison
            var level = await _context.Levels.FindAsync(levelId);
            var unit = await _context.Units.FindAsync(unitId);
            var lesson = await _context.Lessons.FindAsync(lessonId);
            var slide = await _context.Slides.FindAsync(slideId);

            if (level != null) progress.CurrentLevel = level.Position ?? 1;
            if (unit != null) progress.CurrentUnit = unit.Position;
            if (lesson != null) progress.CurrentLesson = lesson.Position;
            if (slide != null) progress.CurrentSlide = slide.Position ?? 1;

            progress.OverallProgressPercent = await CalculateOverallProgressAsync(userId);

            await _context.SaveChangesAsync();
        }

        public async Task<ExceptionEnum> CanAccessLessonAsync(string userId, int lessonId)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Unit)
                .ThenInclude(u => u.Level)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null) return ExceptionEnum.NotFound;

            var hasLevelAccess = await _subscriptionService.HasAccessToLevelAsync(userId, lesson.Unit.Level.Id);
            if (!hasLevelAccess) return ExceptionEnum.AccesDenied;

            var progress = await GetUserProgressAsync(userId);
            if (progress is null) return ExceptionEnum.NeedSupport;


            return /*lesson.Position <= progress.CurrentLesson || lesson.Unit.Level.Position < progress.CurrentLevel ?*/ ExceptionEnum.successful /*: ExceptionEnum.DontReachYet*/;
        }

        public async Task<decimal> CalculateOverallProgressAsync(string userId)
        {
            var userSlideProgress = await _context.UserSlideProgress
                .Where(usp => usp.UserId == userId && usp.IsCompleted)
                .CountAsync();

            var totalSlides = await _context.Slides.CountAsync(s => s.Status);

            if (totalSlides == 0) return 0;

            return Math.Round((decimal)userSlideProgress / totalSlides * 100, 2);
        }

        public async Task<bool> IsLessonCompletedAsync(string userId, int lessonId)
        {
            var lessonSlides = await _context.Slides
                .Where(s => s.LessonId == lessonId && s.Status)
                .Select(s => s.Id)
                .ToListAsync();

            var completedSlides = await _context.UserSlideProgress
                .Where(usp => usp.UserId == userId &&
                             lessonSlides.Contains(usp.SlideId) &&
                             usp.IsCompleted)
                .CountAsync();

            return completedSlides == lessonSlides.Count;
        }

        public async Task<bool> IsUnitCompletedAsync(string userId, int unitId)
        {
            var unitLessons = await _context.Lessons
                .Where(l => l.UnitId == unitId && l.Status)
                .Select(l => l.Id)
                .ToListAsync();

            foreach (var lessonId in unitLessons)
            {
                if (!await IsLessonCompletedAsync(userId, lessonId))
                    return false;
            }

            return true;
        }

        public async Task<bool> IsLevelCompletedAsync(string userId, int levelId)
        {
            var levelUnits = await _context.Units
                .Where(u => u.LevelId == levelId && u.Status)
                .Select(u => u.Id)
                .ToListAsync();

            foreach (var unitId in levelUnits)
            {
                if (!await IsUnitCompletedAsync(userId, unitId))
                    return false;
            }

            return true;
        }

        public async Task UpdateStudyStreakAsync(string userId)
        {
            var progress = await GetUserProgressAsync(userId);
            var today = DateTime.UtcNow.Date;

            if (progress.LastStudyDate?.Date == today.AddDays(-1))
            {
                // Consecutive day
                progress.StudyStreak++;
            }
            else if (progress.LastStudyDate?.Date != today)
            {
                // Streak broken or first time
                progress.StudyStreak = 1;
            }

            progress.LastStudyDate = today;
            await _context.SaveChangesAsync();
        }
        public async Task<LessonProgress> StartOrRestartLessonAsync(string userId, int lessonId)
        {
            var progress = await _context.LessonProgress
                .Include(lp => lp.Lesson) // optional if you need related info
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (progress == null)
            {
                // Create fresh progress
                progress = new LessonProgress
                {
                    UserId = userId,
                    LessonId = lessonId,
                    IsStarted = true,
                    IsCompleted = false,
                    CurrentSlideIndex = 0,
                    StartedAt = DateTime.UtcNow,
                    Score = 0
                };
                _context.LessonProgress.Add(progress);
            }
            else
            {
               
                progress.IsStarted = true;
                progress.IsCompleted = false;
                progress.CurrentSlideIndex = 0;
                progress.StartedAt = DateTime.UtcNow;
                progress.CompletedAt = null;
                progress.TotalTimeSpent = TimeSpan.Zero;
                progress.Score = 0;

            }

            await _context.SaveChangesAsync();
            return progress;
        }

        public async Task<ProgressModel?> GetLessonProgressAsync(string userId, int lessonId)
        {
            var progress = await _context.LessonProgress
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (progress == null)
                return null;

            ProgressModel CurrentProgress = new ProgressModel
            {
                    
                CurrentSlideIndex = progress.CurrentSlideIndex,
                Score = progress.Score,
                LessonCount = 10
            };

            return CurrentProgress;
        }

        public async Task CompleteLessonAsync(string userId, int lessonId)
        {
            var progress = await _context.LessonProgress
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (progress != null)
            {
                progress.IsCompleted = true;
                progress.CompletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            // Update overall user progress
            var lesson = await _context.Lessons
                .Include(l => l.Unit)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson != null)
            {
                await UpdateProgressAsync(userId, lesson.Unit.LevelId, lesson.UnitId, lessonId, 0);
            }
        }

        public async Task<bool> UpdateLessonProgress(string UserId, int LessonId,int CurrentSlideIndex, bool Answer, bool IsCompleted = false)
        {
            var progress =await _context.LessonProgress.Where(x => x.UserId == UserId && x.LessonId == LessonId).FirstOrDefaultAsync();
            if (progress == null) return false;

            if(progress.CurrentSlideIndex < CurrentSlideIndex && Answer)
            {
            
                progress.Score = ++ progress.Score;

            }

            progress.IsCompleted = IsCompleted;
            try
            {
                _context.Update(progress);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public async Task<bool> UpdateLessonProgressIndex(string UserId, int LessonId, int CurrentIndex)
        {
            var progress = await _context.LessonProgress.Where(x => x.UserId == UserId && x.LessonId == LessonId).FirstOrDefaultAsync();
            if (progress == null) return false;

            if (progress.CurrentSlideIndex < CurrentIndex)
            {
                progress.CurrentSlideIndex = CurrentIndex;
            }

            try
            {
                _context.Update(progress);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }

    }
}
