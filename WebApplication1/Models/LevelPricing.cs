using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class LevelPricing
    {
        public int Id { get; set; }
        public int LevelId { get; set; }

        [Required]
        [StringLength(50)]
        public string PriceType { get; set; } // 'one_time', 'subscription'

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [StringLength(3)]
        public string Currency { get; set; } = "USD";

        [Column(TypeName = "decimal(10,2)")]
        public decimal? DiscountedAmount { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Level Level { get; set; }
    }
}
