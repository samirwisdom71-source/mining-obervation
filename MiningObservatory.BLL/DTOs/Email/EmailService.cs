using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Security;
using MailKit.Net.Smtp;

namespace MiningObservatory.BLL.DTOs.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }
        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.DisplayName ?? _emailSettings.MailFrom, _emailSettings.MailFrom));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = builder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();

            try
            {
                // Safely parse port from config
                if (!int.TryParse(_emailSettings.MailPort, out int port))
                    throw new InvalidOperationException("Invalid SMTP port in configuration.");

                // Decide socket option
                var secureSocketOptions = port switch
                {
                    465 => SecureSocketOptions.SslOnConnect,    // Implicit SSL (rarely used)
                    587 => SecureSocketOptions.StartTls,        // STARTTLS (Office 365 standard)
                    25 => SecureSocketOptions.StartTls,         // STARTTLS over port 25 (legacy)
                    _ => SecureSocketOptions.Auto               // fallback
                };

                // Connect to SMTP server
                await client.ConnectAsync(_emailSettings.MailHost, int.Parse(_emailSettings.MailPort), secureSocketOptions);

                // Authenticate only if credentials are provided
                if (!string.IsNullOrWhiteSpace(_emailSettings.MailUserName) &&
                    !string.IsNullOrWhiteSpace(_emailSettings.MailPassword))
                {
                    await client.AuthenticateAsync(_emailSettings.MailUserName, _emailSettings.MailPassword);
                }

                // Send the email
                await client.SendAsync(message);
            }
            catch (SmtpCommandException ex) when (ex.Message.Contains("5.7.139"))
            {
                // Special handling for Microsoft SMTP AUTH disabled error
                Console.WriteLine("🔥 ERROR: SMTP AUTH is disabled for this tenant. Please contact the Microsoft 365 administrator to enable it. https://aka.ms/smtp_auth_disabled");
                throw new InvalidOperationException("SMTP AUTH is disabled for this tenant. Contact M365 admin.", ex);
            }
            catch (SmtpCommandException ex)
            {
                Console.WriteLine($"SMTP Command Error: {ex.StatusCode}: {ex.Message}");
                throw;
            }
            catch (SmtpProtocolException ex)
            {
                Console.WriteLine($"SMTP Protocol Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Email Sending Error: {ex.Message}");
                throw;
            }
            finally
            {
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(true);
                }
            }
        }



    }
}
