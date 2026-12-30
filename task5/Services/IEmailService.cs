namespace task5.Services
{
    public interface IEmailService
    {
        Task SendVerificationEmailAsync(string recipientEmail, string confirmationLink);
        Task SendPasswordResetEmailAsync(string recipientEmail, string resetLink);
    }
}