using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;
using System.Text.Encodings.Web;

namespace task5.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendVerificationEmailAsync(string recipientEmail, string confirmationLink)
        {
            var emailSettings = _configuration.GetSection("EmailSettings");

            var senderEmail = emailSettings["SenderEmail"];
            var senderPassword = emailSettings["SenderPassword"];
            var smtpServer = emailSettings["SmtpServer"];
            var smtpPort = emailSettings["SmtpPort"];

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(senderPassword) ||
                string.IsNullOrWhiteSpace(smtpServer) ||
                !int.TryParse(smtpPort, out int port))
            {
                throw new InvalidOperationException("Email settings are not configured correctly.");
            }

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Task5", senderEmail));
            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = "Confirm your Task5 account";
            var safeLink = HtmlEncoder.Default.Encode(confirmationLink);
            message.Body = new BodyBuilder
            {
                TextBody =
                    $"Please confirm your email by opening this link:\n{confirmationLink}",

                HtmlBody = $"""
                    <h2>Welcome to Task5!</h2>
                    <p>Please confirm your email address by clicking the link below:</p>
                    <p><a href="{safeLink}">Confirm email</a></p>
                    <p>This link will expire in 24 hours.</p>
                    """
            }.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                smtpServer,
                port,
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(senderEmail, senderPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
