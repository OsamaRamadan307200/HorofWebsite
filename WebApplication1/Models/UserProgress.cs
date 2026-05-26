using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class UserProgress
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int? LevelId { get; set; }
        public int? UnitId { get; set; }
        public int? LessonId { get; set; }
        public int? SlideId { get; set; }

        public int CurrentLevel { get; set; } = 1;
        public int CurrentUnit { get; set; } = 1;
        public int CurrentLesson { get; set; } = 1;
        public int CurrentSlide { get; set; } = 1;

        [Column(TypeName = "decimal(5,2)")]
        public decimal OverallProgressPercent { get; set; } = 0;

        public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
        public int StudyStreak { get; set; } = 0;
        public DateTime? LastStudyDate { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Level? Level { get; set; }
        public virtual Unit? Unit { get; set; }
        public virtual Lesson? Lesson { get; set; }
        public virtual Slide? Slide { get; set; }
    }
}
