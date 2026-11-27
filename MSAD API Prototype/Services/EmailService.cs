using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace MSAD_API_Prototype.Services
{
    public class EmailSettings
    {
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public bool EnableSsl { get; set; } = true;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "SwapSpot CIT-U";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FrontendBaseUrl { get; set; } = "http://localhost:3000";
    }

    public class EmailSendResult
    {
        public bool SentViaSmtp { get; set; }
        public string VerificationCode { get; set; } = string.Empty;
    }

    public interface IEmailService
    {
        Task<EmailSendResult> SendVerificationCodeAsync(string recipientEmail, string code);
        Task<bool> SendRoleChangeEmailAsync(string recipientEmail, string oldRole, string newRole);
    }

    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<EmailSettings> settings, ILogger<SmtpEmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<EmailSendResult> SendVerificationCodeAsync(string recipientEmail, string code)
        {
            var isConfigured = !string.IsNullOrWhiteSpace(_settings.SmtpHost)
                && !string.IsNullOrWhiteSpace(_settings.SenderEmail)
                && !string.IsNullOrWhiteSpace(_settings.Password);

            if (!isConfigured)
            {
                _logger.LogWarning(
                    "SMTP is not configured yet. Verification code for {Email}: {Code}",
                    recipientEmail,
                    code);

                return new EmailSendResult
                {
                    SentViaSmtp = false,
                    VerificationCode = code
                };
            }

            var subject = "SwapSpot account confirmation";
            var plainBody =
                $"Hi,\n\n" +
                $"Your SwapSpot confirmation code is: {code}\n\n" +
                $"Enter this 6-digit code in the app within 15 minutes to activate your account.\n\n" +
                $"If you did not request this, you can ignore this message.";

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, "SwapSpot"),
                Subject = subject,
                Body = plainBody,
                IsBodyHtml = false
            };
            message.To.Add(recipientEmail);

            var username = string.IsNullOrWhiteSpace(_settings.Username)
                ? _settings.SenderEmail
                : _settings.Username;

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(username, _settings.Password)
            };

            await client.SendMailAsync(message);
            _logger.LogInformation("Verification code email sent to {Email}", recipientEmail);

            return new EmailSendResult
            {
                SentViaSmtp = true,
                VerificationCode = code
            };
        }

        // Used by AdminController to notify a user in Outlook when their SwapSpot role is updated.
        public async Task<bool> SendRoleChangeEmailAsync(string recipientEmail, string oldRole, string newRole)
        {
            var isConfigured = !string.IsNullOrWhiteSpace(_settings.SmtpHost)
                && !string.IsNullOrWhiteSpace(_settings.SenderEmail)
                && !string.IsNullOrWhiteSpace(_settings.Password);

            if (!isConfigured)
            {
                _logger.LogWarning(
                    "SMTP not configured. Role change notification for {Email}: {OldRole} -> {NewRole}",
                    recipientEmail,
                    oldRole,
                    newRole);
                return false;
            }

            var subject = "SwapSpot account role updated";
            var plainBody =
                $"Hi,\n\n" +
                $"Your SwapSpot account role has been updated from {oldRole} to {newRole}.\n\n" +
                $"Please open SwapSpot to see your new workspace.\n\n" +
                $"— SwapSpot";

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, "SwapSpot"),
                Subject = subject,
                Body = plainBody,
                IsBodyHtml = false
            };
            message.To.Add(recipientEmail);

            var username = string.IsNullOrWhiteSpace(_settings.Username)
                ? _settings.SenderEmail
                : _settings.Username;

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(username, _settings.Password)
            };

            await client.SendMailAsync(message);
            _logger.LogInformation("Role change email sent to {Email} ({OldRole} -> {NewRole})", recipientEmail, oldRole, newRole);
            return true;
        }
    }
}
