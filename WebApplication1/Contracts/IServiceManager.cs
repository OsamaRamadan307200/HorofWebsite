using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Contracts
{
    public interface IServiceManager
    {
        ILevelService LevelService { get; }
        IUnitService UnitService { get; }
        ILessonService LessonService { get; }
        ISlideService SlideService { get; }
    }
    public interface ILevelService
    {
        Task<IEnumerable<Level>> GetLevels(bool trackChanges);
        Task<Level> GetLevel(string levelUrl, bool trackChanges);
        Task<string?> GetLevelUrlByLessonId(int lessonId);
    }
    public interface ILessonService
    {
        Task<IEnumerable<Lesson>> GetAllLessons(string unitUrl, bool trackChanges);
        Task<Lesson> GetLesson(string lessonUrl, bool trackChanges);
        Task<Lesson> GetLessonById(int lessonid, bool trackChanges);

    }
    public interface ISlideService
    {
        Task<Slide?> GetSlideById(int slideId);
        Task<Slide?> GetSlide(int lessonId, int Position);
        Task<SlideModel?> GetSlideByUrl(Guid SlideUrl);
        Task<SlideAnswerModel?> CheckAnswer(Guid SlideUrl, string Answer);
        int? GetSlideNoByLessonID(int lessonid);


    }
    public interface IUnitService
    {
        Task<IEnumerable<Unit>> GetAllUnits(string levelUrl, bool trackChanges);
        Task<Unit> GetUnit(string unitUrl, bool trackChanges);
    }
}
