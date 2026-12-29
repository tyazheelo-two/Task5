using task5.Models;

namespace task5.Services
{
    public interface IUserService
    {
        Task<Guid?> RegisterAsync(RegisterViewModel model);
        Task<LoginResult> LoginAsync(LoginViewModel model);
        Task<List<User>> GetAllUsersAsync();
        Task<int> BlockUsersAsync(List<Guid> userIds);
        Task<int> UnblockUsersAsync(List<Guid> userIds);
        Task<int> DeleteUsersAsync(List<Guid> userIds);
    }
}
