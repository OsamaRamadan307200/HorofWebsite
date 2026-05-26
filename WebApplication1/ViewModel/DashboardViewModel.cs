using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class DashboardViewModel
    {
        public UserProgress Progress { get; set; }
        public List<UserSubscription> Subscriptions { get; set; }
        public List<Level> AvailableLevels { get; set; }
    }
}
