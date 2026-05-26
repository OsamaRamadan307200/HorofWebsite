using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class UserSubscription
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int LevelId { get; set; }

        [Required]
        [StringLength(50)]
        public string SubscriptionType { get; set; } // 'single_level', 'monthly', 'yearly', 'lifetime'

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        [StringLength(200)]
        public string? PaymentId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // 'active', 'expired', 'cancelled', 'pending'

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CancelledAt { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Level Level { get; set; }
    }
}
