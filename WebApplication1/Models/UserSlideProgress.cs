using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UserSlideProgress
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int SlideId { get; set; }

        public bool IsCompleted { get; set; } = false;
        public int? Score { get; set; }
        public int TimeSpent { get; set; } = 0; // in seconds
        public DateTime? CompletedAt { get; set; }
        public int AttemptCount { get; set; } = 0;
        public int? BestScore { get; set; }
        public string Answer { get; set; }
        public bool IsCorrect { get; set; } = false;

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Slide Slide { get; set; }
    }
}
