namespace task5.Services
{
    public class EmailBackgroundService : BackgroundService
    {
        private readonly IEmailQueue _emailQueue;
        private readonly IServiceScopeFactory _scopeFactory;

        public EmailBackgroundService(IEmailQueue emailQueue, IServiceScopeFactory scopeFactory)
        {
            _emailQueue = emailQueue;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var email in _emailQueue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                    if (email.IsPasswordReset)
                    {
                        await emailService.SendPasswordResetEmailAsync(email.Email, email.Link);
                    }
                    else
                    {
                        await emailService.SendVerificationEmailAsync(email.Email, email.Link);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to send email: {ex.Message}");
                }
            }
        }
    }
}
