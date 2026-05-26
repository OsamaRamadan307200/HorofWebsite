using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UserActivityLog
    {
        public long Id { get; set; }
        public string? UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string ActivityType { get; set; } // 'login', 'access_level', 'complete_lesson', 'purchase'

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [StringLength(45)]
        public string? IpAddress { get; set; }

        [StringLength(1000)]
        public string? UserAgent { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser? User { get; set; }
    }
}
