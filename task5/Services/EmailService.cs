
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using MimeKit;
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
            var clientId = _configuration["Gmail:ClientId"];
            var clientSecret = _configuration["Gmail:ClientSecret"];
            var refreshToken = _configuration["Gmail:RefreshToken"];
            var senderEmail = _configuration["Gmail:SenderEmail"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(clientSecret) ||
                string.IsNullOrWhiteSpace(refreshToken) ||
                string.IsNullOrWhiteSpace(senderEmail))
            {
                throw new InvalidOperationException(
                    "Gmail API settings are not configured correctly.");
            }

            var credential = new UserCredential(
                new GoogleAuthorizationCodeFlow(
                    new GoogleAuthorizationCodeFlow.Initializer
                    {
                        ClientSecrets = new ClientSecrets
                        {
                            ClientId = clientId,
                            ClientSecret = clientSecret
                        },
                        Scopes = new[] { GmailService.Scope.GmailSend }
                    }),
                "user",
                new TokenResponse { RefreshToken = refreshToken }
                );

            var gmailService = new GmailService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Task5"
                });

            var safeLink = HtmlEncoder.Default.Encode(confirmationLink);

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Task5", senderEmail));
            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = "Confirm your Task5 account";

            message.Body = new BodyBuilder
            {
                TextBody = $"""
                    Please confirm your email by opening this link:
                    {confirmationLink}

                    This link will expire in 24 hours.
                    """,

                HtmlBody = $"""
                    <h2>Welcome to Task5!</h2>
                    <p>Please confirm your email address by clicking the link below:</p>
                    <p><a href="{safeLink}">Confirm email</a></p>
                    <p>This link will expire in 24 hours.</p>
                    """
            }.ToMessageBody();

            using var stream = new MemoryStream();
            await message.WriteToAsync(stream);

            var gmailMessage = new Message
            {
                Raw = Base64UrlEncode(stream.ToArray())
            };

            await gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();
        }

        public async Task SendPasswordResetEmailAsync(
    string recipientEmail,
    string resetLink)
        {
            var clientId = _configuration["Gmail:ClientId"];
            var clientSecret = _configuration["Gmail:ClientSecret"];
            var refreshToken = _configuration["Gmail:RefreshToken"];
            var senderEmail = _configuration["Gmail:SenderEmail"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(clientSecret) ||
                string.IsNullOrWhiteSpace(refreshToken) ||
                string.IsNullOrWhiteSpace(senderEmail))
            {
                throw new InvalidOperationException(
                    "Gmail API settings are not configured correctly.");
            }

            var credential = new UserCredential(
                new GoogleAuthorizationCodeFlow(
                    new GoogleAuthorizationCodeFlow.Initializer
                    {
                        ClientSecrets = new ClientSecrets
                        {
                            ClientId = clientId,
                            ClientSecret = clientSecret
                        },
                        Scopes = new[] { GmailService.Scope.GmailSend }
                    }),
                "user",
                new TokenResponse { RefreshToken = refreshToken });

            var gmailService = new GmailService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Task5"
                });

            var safeLink = HtmlEncoder.Default.Encode(resetLink);

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("Task5", senderEmail));
            message.To.Add(MailboxAddress.Parse(recipientEmail));
            message.Subject = "Reset your Task5 password";

            message.Body = new BodyBuilder
            {
                TextBody = $"""
            You requested to reset your Task5 password.
            Open this link to create a new password:
            {resetLink}

            This link will expire in 1 hour.
            If you did not request this, you can ignore this email.
            """,

                HtmlBody = $"""
            <h2>Password Reset</h2>
            <p>You requested to reset your Task5 password.</p>
            <p><a href="{safeLink}">Reset password</a></p>
            <p>This link will expire in 1 hour.</p>
            <p>If you did not request this, you can ignore this email.</p>
            """
            }.ToMessageBody();

            using var stream = new MemoryStream();
            await message.WriteToAsync(stream);

            var gmailMessage = new Message
            {
                Raw = Base64UrlEncode(stream.ToArray())
            };

            await gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();
        }

        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }
    }
}
