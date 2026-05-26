using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Models;

namespace WebApplication1.Service
{
    public class LessonService:ILessonService
    {
        private readonly HorofContentContext _context;
        public LessonService(HorofContentContext repository)
        {
            _context = repository;
        }

        public async Task<IEnumerable<Lesson>> GetAllLessons(string unitUrl, bool trackChanges)
        {
            var unit = await _context.Units.Where(x=>x.Url == unitUrl).AsNoTracking().FirstOrDefaultAsync();
            if (unit is null)
            {
                throw new NotImplementedException();
            }

            var lessons = await _context.Lessons.AsNoTracking().Where(x=>x.UnitId == unit.Id).ToListAsync();
            return lessons;
        }

        public async Task<Lesson> GetLesson(string lessonUrl, bool trackChanges)
        {
            var Lesson = await _context.Lessons.AsNoTracking().FirstOrDefaultAsync(x=>x.Url == lessonUrl);
            return Lesson;
        }

        public async Task<Lesson> GetLessonById(int lessonid, bool trackChanges)
        {
            var lesson = await _context.Lessons.AsNoTracking().FirstOrDefaultAsync(x=>x.Id == lessonid);

            return lesson;
        }


    }
}
