namespace task5.Services
{
    public interface IEmailVerificationService
    {
        Task<string> CreateTokenAsync(Guid userId);
        Task<bool> ConfirmEmailAsync(string token);
    }
}
