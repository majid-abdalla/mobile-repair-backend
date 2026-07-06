using Microsoft.Extensions.Logging;

namespace MobileRepairMangmentSystem.Helpers
{
    public class EmailHelper
    {
        private readonly ILogger<EmailHelper> _logger;

        public EmailHelper(ILogger<EmailHelper> logger)
        {
            _logger = logger;
        }

        public void SendPasswordResetEmail(string toEmail, string resetToken)
        {
            // Placeholder only - no real SMTP/email service wired up for this project.
            // In production this would call an SMTP client or an email API instead.
            _logger.LogInformation("Password reset requested for {Email}. Reset token: {Token}", toEmail, resetToken);
        }
    }
}