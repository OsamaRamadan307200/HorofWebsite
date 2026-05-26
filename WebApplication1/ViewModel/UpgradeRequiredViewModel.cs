using WebApplication1.enums;
using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class UpgradeRequiredViewModel
    {
        public Level Level { get; set; }
        public Dictionary<SubscriptionType, decimal> Prices { get; set; }
    }
}
