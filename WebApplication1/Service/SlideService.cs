
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Contracts;
using WebApplication1.Factory;
using WebApplication1.Models;
using WebApplication1.SlideType;
using WebApplication1.ViewModel;

namespace WebApplication1.Service
{
    public class SlideService : ISlideService
    {
        private readonly HorofContentContext _context;
        private readonly IFactoryManager _factory;
        public SlideService(HorofContentContext repository, IFactoryManager factory)
        {
            _factory = factory;
            _context = repository;
        }
       
        public async Task<Slide?> GetSlideById(int slideId)
        {
            var Slide = await _context.Slides.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==slideId);
            return Slide;
        }

        public async Task<Slide?> GetSlide(int lessonId, int Position)
        {
            var Slide = await _context.Slides.AsNoTracking()
                .FirstOrDefaultAsync(x => x.LessonId == lessonId && x.Position == Position);
            return Slide;
        }

        public async Task<SlideModel?> GetSlideByUrl(Guid SlideUrl)
        {
            var slide = await _context.Slides.Where(x => x.Url_Id == SlideUrl).Select( x => new SlideModel
            {
                SlideUrl = x.Url_Id,
                Name = x.Name,
                Description = x.Description,
                Content = x.SlideContent,
                Point = x.points.Value,
                MaterTypeName = x.MasterSlideType.Name,
                MaterTypeClass = x.MasterSlideType.TypeClassName,
                MaterTypeDescription = x.MasterSlideType.Description,
                lessonId = x.LessonId,
                lessonName = x.Lesson.Name,
                LessonCount = x.Lesson.Slides.Count,
                unitName = x.Lesson.Unit.Name,
                levelLink = x.Lesson.Unit.Level.Url,
                LevelName = x.Lesson.Unit.Level.Name,
                levelId = x.Lesson.Unit.Level.Id,
                position = x.Position.Value,
                MaterTypeId = x.MasterSlideTypeId,
            }).FirstOrDefaultAsync();

            if(slide is not null)
            {
                slide.SlideContent = _factory.SlideFactory.DeserializeSlide(slide.MaterTypeClass, slide.Content);
            }

            return slide;
        }

        public async Task<SlideAnswerModel?> CheckAnswer(Guid SlideUrl , string Answer)
        {
            try
            {
                var slide = await _context.Slides.AsNoTracking()
                       .Where(x => x.Url_Id == SlideUrl)
                       .Select(x => new SlideAnswerModel
                       {
                           Answer = x.Answer,
                           points = x.points,
                           Position = x.Position.Value,
                           ClassName = x.MasterSlideType.TypeClassName ?? "",
                           lessonId = x.LessonId,
                       }).FirstOrDefaultAsync();

                if (slide is null) return null;

                SlideBase SlideContent = new SlideBase();
                slide.Check = SlideContent.ValidateAnswer(Answer, slide.Answer ?? "");

                return slide;
            }
            catch 
            {
                return null;
            }
           
        }

        public int? GetSlideNoByLessonID(int lessonid)
        {
            return _context.Slides.Count(x=>x.LessonId == lessonid);
        }
    }
}
