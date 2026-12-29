using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using task5.Models;

namespace task5.Services
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly ApplicationDbContext _context;
        
        public EmailVerificationService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<string> CreateTokenAsync(Guid userId)
        {
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var tokenBytes = RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToHexString(tokenBytes);
            var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

            var verificationToken = new EmailVerificationToken
            {
                UserId = userId,
                TokenHash = tokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            _context.EmailVerificationTokens.Add(verificationToken);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task<bool> ConfirmEmailAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }
            byte[] tokenBytes = Convert.FromHexString(token);
            var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

            var verificationToken = await _context.EmailVerificationTokens
                .Include(t => t.User)
                .SingleOrDefaultAsync(t =>
                    t.TokenHash == tokenHash &&
                    t.UsedAt == null &&
                    t.ExpiresAt > DateTime.UtcNow);

            if (verificationToken == null)
            {
                return false;
            }

            var user = verificationToken.User;

            if (user.Status == "unverified")
            {
                user.Status = "active";
                user.EmailVerifiedAt = DateTime.UtcNow;
                user.Version++;
            }
            else if (user.Status == "blocked")
            {
                user.EmailVerifiedAt ??= DateTime.UtcNow;
                if (user.PreviousStatus == "unverified")
                {
                    user.PreviousStatus = "active";
                    user.Version++;
                }
            }
            else
            {
                return false;
            }

            verificationToken.UsedAt = DateTime.UtcNow;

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
