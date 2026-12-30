using System.Threading.Channels;

namespace task5.Services
{
    public class EmailQueue : IEmailQueue
    {
        private readonly Channel<(string Email, string Link, bool IsPasswordReset)> _queue =
           Channel.CreateUnbounded<(string Email, string Link, bool IsPasswordReset)>();

        public async Task QueueVerificationEmailAsync(string recipientEmail, string confirmationLink)
        {
            await _queue.Writer.WriteAsync((recipientEmail, confirmationLink, false));
        }
        public async Task QueuePasswordResetEmailAsync(string recipientEmail, string resetLink)
        {
            await _queue.Writer.WriteAsync((recipientEmail, resetLink, true));
        }

        public IAsyncEnumerable<(string Email, string Link, bool IsPasswordReset)> ReadAllAsync(
            CancellationToken cancellationToken)
        {
            return _queue.Reader.ReadAllAsync(cancellationToken);
        }
    }
}
