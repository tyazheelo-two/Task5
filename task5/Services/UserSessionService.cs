using Microsoft.EntityFrameworkCore;
using task5.Models;
namespace task5.Services
{
    public class UserSessionService : IUserSessionService
    {
        private readonly ApplicationDbContext _context;

        public UserSessionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsUserActiveAsync(Guid userId)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == userId && u.Status != "blocked");
        }
    }
}
