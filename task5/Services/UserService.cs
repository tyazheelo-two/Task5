using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using task5.Models;

namespace task5.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<LoginResult> LoginAsync(LoginViewModel model)
        {
            var email = model.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .SingleOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return new LoginResult();
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password
            );

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return new LoginResult();
            }

            if (user.Status == "blocked")
            {
                return new LoginResult
                {
                    IsBlocked = true
                };
            }

            user.LastLogin = DateTime.UtcNow;
            user.Version++;

            await _context.SaveChangesAsync();
            return new LoginResult
            {
                User = user
            };
        }

        public async Task<Guid?> RegisterAsync(RegisterViewModel model)
        {
            var user = new User
            {
                Name = model.Name,
                Email = model.Email.Trim().ToLowerInvariant(),
                Status = "unverified",
                EmailVerifiedAt = null,
                CreatedAt = DateTime.UtcNow,
                Version = 1
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
                return user.Id;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg && pg.SqlState == "23505" 
                && pg.ConstraintName == "IX_Users_Email")
            {     
                return null;
            }
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .OrderBy(u => u.LastLogin == null)
                .ThenByDescending(u => u.LastLogin)
                .ThenBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<int> BlockUsersAsync(List<Guid> userIds)
        {
            if (userIds.Count == 0)
            {
                return 0;
            }

            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToListAsync();

            var blockedCount = 0;

            foreach (var user in users)
            {
                if (user.Status == "blocked")
                {
                    continue;
                }

                user.PreviousStatus = user.Status;
                user.Status = "blocked";
                user.Version++;

                blockedCount++;
            }

            if (blockedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return blockedCount;
        }

        public async Task<int> UnblockUsersAsync(List<Guid> userIds)
        {
            if (userIds.Count == 0)
            {
                return 0;
            }

            var users = await _context.Users
                .Where(u => u.Status == "blocked" && userIds.Contains(u.Id))
                .ToListAsync();

            var unblockedCount = 0;

            foreach (var user in users)
            {
                if (user.PreviousStatus == "active" || user.PreviousStatus == "unverified")
                {
                    user.Status = user.PreviousStatus;
                    user.PreviousStatus = null;
                    user.Version++;

                    unblockedCount++;
                }
            }

            if (unblockedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return unblockedCount;
        }

        public async Task<int> DeleteUsersAsync(List<Guid> userIds)
        {
            var ids = userIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return 0;
            }

            var users = await _context.Users
                .Where(u => ids.Contains(u.Id))
                .ToListAsync();

            var deletedCount = users.Count;

            if (deletedCount > 0)
            {
                _context.Users.RemoveRange(users);
                await _context.SaveChangesAsync();
            }

            return deletedCount;
        }
    }
}