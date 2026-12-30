using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using task5.Models;

namespace task5.Services
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public PasswordResetService(
            ApplicationDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<string?> CreateResetTokenAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();

            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user == null)
            {
                return null;
            }

            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToHexString(tokenBytes);
            var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            _context.PasswordResetTokens.Add(resetToken);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            byte[] tokenBytes;

            tokenBytes = Convert.FromHexString(token);

            var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

            var resetToken = await _context.PasswordResetTokens
                .Include(t => t.User)
                .SingleOrDefaultAsync(t =>
                    t.TokenHash == tokenHash &&
                    t.UsedAt == null &&
                    t.ExpiresAt > DateTime.UtcNow);

            if (resetToken == null)
            {
                return false;
            }

            var user = resetToken.User;
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.Version++;

            resetToken.UsedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}
