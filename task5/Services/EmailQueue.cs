using System.Threading.Channels;

namespace task5.Services
{
    public class EmailQueue : IEmailQueue
    {
        private readonly Channel<(string Email, string Link)> _queue =
            Channel.CreateUnbounded<(string Email, string Link)>();

        public async Task QueueEmailAsync(string recipientEmail, string confirmationLink)
        {
            await _queue.Writer.WriteAsync((recipientEmail, confirmationLink));
        }

        public IAsyncEnumerable<(string Email, string Link)> ReadAllAsync(CancellationToken cancellationToken)
        {
            return _queue.Reader.ReadAllAsync(cancellationToken);
        }
    }
}
