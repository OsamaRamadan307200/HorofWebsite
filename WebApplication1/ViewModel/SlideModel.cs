using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using WebApplication1.Models;
using WebApplication1.SlideType;

namespace WebApplication1.ViewModel
{
    public class SlideModel
    {
        public Guid? SlideUrl { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? lessonId { get; set; }
        public int? levelId { get; set; }
        public string? lessonName { get; set; }
        public string? levelLink { get; set; }
        public string? LevelName { get; set; }
        public string? unitName { get; set; }
        public int LessonCount { get; set; }
        public int Point { get; set; }
        public int position { get; set; }
        public int? MaterTypeId { get; set; }
        public string? MaterTypeName { get; set; }
        public string? MaterTypeDescription { get; set; }
        public string? MaterTypeClass { get; set; }
        public string? Content { get; set; }
        public int? StatusOfNextSlide { get; set; }
        public string? NextSlideUrl { get; set; }
        public SlideBase? SlideContent { get; set; }
    }
}
