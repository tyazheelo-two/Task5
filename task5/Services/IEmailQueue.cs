namespace task5.Services
{
    public interface IEmailQueue
    {
        Task QueueVerificationEmailAsync(string recipientEmail, string confirmationLink);
        Task QueuePasswordResetEmailAsync(string recipientEmail, string resetLink);
        IAsyncEnumerable<(string Email, string Link, bool IsPasswordReset)> ReadAllAsync(CancellationToken cancellationToken);
    }
}
