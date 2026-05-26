using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using WebApplication1.Contracts.GeneralServices;
using WebApplication1.Models;

namespace WebApplication1.GeneralServices
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public async Task SendConfirmationEmailAsync(string email, string confirmationUrl)
        {
            var subject = "Confirm Your Email Address";
            var body = GetEmailTemplate("EmailConfirmation")
                .Replace("{{ConfirmationUrl}}", confirmationUrl)
                .Replace("{{Email}}", email);

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string email, string resetUrl)
        {
            var subject = "Reset Your Password";
            var body = GetEmailTemplate("PasswordReset")
                .Replace("{{ResetUrl}}", resetUrl)
                .Replace("{{Email}}", email);

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string email, string firstName)
        {
            var subject = "Welcome to Arabic Learning Platform!";
            var body = GetEmailTemplate("Welcome")
                .Replace("{{FirstName}}", firstName)
                .Replace("{{Email}}", email);

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendPaymentConfirmationAsync(string email, PaymentTransaction transaction)
        {
            var subject = "Payment Confirmation - Thank You!";
            var body = GetEmailTemplate("PaymentConfirmation")
                .Replace("{{Amount}}", transaction.Amount.ToString("C"))
                .Replace("{{TransactionId}}", transaction.TransactionId)
                .Replace("{{Date}}", transaction.CreatedAt.ToString("MMMM dd, yyyy"));

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendLevelUnlockedAsync(string email, string firstName, Level level)
        {
            var subject = $"New Level Unlocked: {level.Name}";
            var body = GetEmailTemplate("LevelUnlocked")
                .Replace("{{FirstName}}", firstName)
                .Replace("{{LevelName}}", level.Name)
                .Replace("{{LevelDescription}}", level.Description);

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendReminderEmailAsync(string email, string firstName, int daysSinceLastLogin)
        {
            var subject = "We miss you! Continue your learning journey";
            var body = GetEmailTemplate("StudyReminder")
                .Replace("{{FirstName}}", firstName)
                .Replace("{{DaysSince}}", daysSinceLastLogin.ToString());

            await SendEmailAsync(email, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                throw;
            }
        }

        private string GetEmailTemplate(string templateName)
        {
            var templatePath = Path.Combine("wwwroot", "templates", "email", $"{templateName}.html");

            if (File.Exists(templatePath))
            {
                return File.ReadAllText(templatePath);
            }

            return GetDefaultTemplate(templateName);
        }

        private string GetDefaultTemplate(string templateName)
        {
            return templateName switch
            {
                "EmailConfirmation" => @"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #007bff;'>Confirm Your Email Address</h2>
                    <p>Thank you for registering with Arabic Learning Platform!</p>
                    <p>Please click the button below to confirm your email address:</p>
                    <a href='{{ConfirmationUrl}}' style='display: inline-block; background-color: #007bff; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; margin: 20px 0;'>Confirm Email</a>
                    <p>If the button doesn't work, copy and paste this link into your browser:</p>
                    <p><a href='{{ConfirmationUrl}}'>{{ConfirmationUrl}}</a></p>
                    <p>Welcome to your Arabic learning journey!</p>
                </div>",

                "PasswordReset" => @"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #007bff;'>Reset Your Password</h2>
                    <p>We received a request to reset your password for your Arabic Learning Platform account.</p>
                    <p>Click the button below to reset your password:</p>
                    <a href='{{ResetUrl}}' style='display: inline-block; background-color: #007bff; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; margin: 20px 0;'>Reset Password</a>
                    <p>This link will expire in 24 hours for security reasons.</p>
                    <p>If you didn't request this password reset, please ignore this email.</p>
                </div>",

                "Welcome" => @"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <h2 style='color: #007bff;'>Welcome to Arabic Learning Platform!</h2>
                    <p>Hi {{FirstName}},</p>
                    <p>Welcome to your Arabic learning journey! We're excited to have you on board.</p>
                    <p>Here's what you can do to get started:</p>
                    <ul>
                        <li>Complete your profile setup</li>
                        <li>Start with Level 1 - Basic Introductions</li>
                        <li>Set your daily learning goals</li>
                        <li>Join our community of learners</li>
                    </ul>
                    <p>Ready to begin? <a href='/dashboard'>Start Learning Now</a></p>
                    <p>Happy learning!<br>The Arabic Learning Platform Team</p>
                </div>",

                _ => "<div style='font-family: Arial, sans-serif;'><p>Default email template</p></div>"
            };
        }
    }

    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
