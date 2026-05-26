using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UserAchievement
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int AchievementId { get; set; }
        public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Achievement Achievement { get; set; }
    }
}
