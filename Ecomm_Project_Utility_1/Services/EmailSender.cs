using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Ecomm_Project_Utility_1.Services
{

    public class EmailSender : IEmailSender
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IOptions<EmailSettings> emailSettings, ILogger<EmailSender> logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        public static void Send(object email, string subject, string body)
        {
            throw new NotImplementedException();
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            if (string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("⚠️ No recipient email provided.");
                return;
            }

            try
            {
                using (var smtpClient = new SmtpClient(_emailSettings.SmtpServer))
                {
                    smtpClient.Port = _emailSettings.Port;
                    smtpClient.Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password);
                    smtpClient.EnableSsl = _emailSettings.EnableSsl;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(_emailSettings.From, _emailSettings.SenderName ?? "Ecomm Team"),
                        Subject = subject,
                        Body = htmlMessage,
                        IsBodyHtml = true
                    };
                    mail.To.Add(email);

                    await smtpClient.SendMailAsync(mail);
                    _logger.LogInformation($"📧 Email sent successfully to {email}");
                }
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError(smtpEx, $"❌ SMTP Error sending email to {email}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to send email to {email}");
            }
        }
    }
}
