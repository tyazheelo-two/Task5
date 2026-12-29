namespace task5.Services
{
    public interface IEmailQueue
    {
        Task QueueEmailAsync(string recipientEmail, string confirmationLink);
        IAsyncEnumerable<(string Email, string Link)> ReadAllAsync(CancellationToken cancellationToken);
    }
}
