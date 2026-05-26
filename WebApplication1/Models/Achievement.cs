using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Achievement
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? IconUrl { get; set; }

        [StringLength(20)]
        public string BadgeColor { get; set; } = "#007bff";

        [Required]
        [StringLength(50)]
        public string RequirementType { get; set; } // 'level_complete', 'streak', 'score', 'time'

        public int RequirementValue { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<UserAchievement> UserAchievements { get; set; } = new List<UserAchievement>();
    }
}
