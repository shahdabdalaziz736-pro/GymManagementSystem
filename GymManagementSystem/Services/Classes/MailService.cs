using GymManagementSystem.MailHelpers;
using GymManagementSystem.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymManagementSystem.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly MailSettings _mailSettings;
        private readonly ILogger<MailService> _logger;

        public MailService(IOptions<MailSettings> options, ILogger<MailService> logger)
        {
            _mailSettings = options.Value;
            _logger = logger;
        }

        public async Task SendEmail(Email email)
        {
            if (string.IsNullOrWhiteSpace(_mailSettings.Host) || string.IsNullOrWhiteSpace(_mailSettings.Password))
                throw new InvalidOperationException("MailSettings are not configured (Host / Password). Use user-secrets in development.");

            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };

            using var smtp = new SmtpClient();
            smtp.Timeout = 15_000;

            try
            {
                await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
                await smtp.SendAsync(mail);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation("Email '{Subject}' sent", email.Subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email '{Subject}'", email.Subject);
                throw;
            }
        }
    }
}
