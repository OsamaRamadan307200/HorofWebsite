namespace WebApplication1.Models
{
    public class LessonProgress
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int LessonId { get; set; }
        public bool IsStarted { get; set; }
        public bool IsCompleted { get; set; }
        public int CurrentSlideIndex { get; set; }
        public int Score { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TimeSpan TotalTimeSpent { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Lesson Lesson { get; set; }
    }
}
