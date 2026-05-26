using WebApplication1.Models;

namespace WebApplication1.Contracts.GeneralServices
{
    public interface IEmailService
    {
        Task SendConfirmationEmailAsync(string email, string confirmationUrl);
        Task SendPasswordResetEmailAsync(string email, string resetUrl);
        Task SendWelcomeEmailAsync(string email, string firstName);
        Task SendPaymentConfirmationAsync(string email, PaymentTransaction transaction);
        Task SendLevelUnlockedAsync(string email, string firstName, Level level);
        Task SendReminderEmailAsync(string email, string firstName, int daysSinceLastLogin);
    }
}
