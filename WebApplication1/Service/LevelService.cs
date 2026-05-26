
using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Models;

namespace WebApplication1.Service
{
    internal sealed class LevelService:ILevelService
    {
        private readonly HorofContentContext _context;
        
        public LevelService(HorofContentContext context)
        {
            _context = context;
        }
       
        public async Task<IEnumerable<Level>> GetLevels(bool trackChanges)
        {
            var Levels = await _context.Levels.AsNoTracking().ToListAsync();
            return Levels;
        }

        public async Task<Level> GetLevel(string levelUrl, bool trackChanges)
        {
            var Level =await _context.Levels.AsNoTracking().FirstOrDefaultAsync(x=>x.Url == levelUrl);
            return Level;
        }

        public async Task<string?> GetLevelUrlByLessonId(int lessonId)
        {
            var levelUrl = await _context.Lessons
                    .Where(l => l.Id == lessonId)
                    .Select(l => l.Unit.Level.Url)
                    .FirstOrDefaultAsync();

            return levelUrl;
        }

    }
}
