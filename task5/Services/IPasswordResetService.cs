namespace task5.Services
{
    public interface IPasswordResetService
    {
        Task<string?> CreateResetTokenAsync(string email);

        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
}
