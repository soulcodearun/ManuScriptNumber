using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using ManuScriptNumber.Services;
using System.Linq;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
namespace ManuScriptNumber.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailAsync(IEnumerable<string> recipients, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("CDRI Publication System", _settings.Username));

            foreach (var to in recipients.Distinct())
            {
                if (!string.IsNullOrWhiteSpace(to))
                    message.To.Add(MailboxAddress.Parse(to));
            }

            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

            using var client = new SmtpClient();
            // Use StartTls on port 587
            await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
