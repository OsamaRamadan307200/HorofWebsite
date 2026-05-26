using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int LevelId { get; set; }

        [Required]
        [StringLength(200)]
        public string TransactionId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentProvider { get; set; } // 'stripe', 'paypal'

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // 'succeeded', 'failed', 'pending', 'refunded'

        [StringLength(200)]
        public string? PaymentIntentId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; }
        public virtual Level Level { get; set; }
    }

}
