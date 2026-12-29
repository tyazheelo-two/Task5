namespace task5.Services
{
    public interface IUserSessionService
    {
        Task<bool> IsUserActiveAsync(Guid userId);
    }
}
