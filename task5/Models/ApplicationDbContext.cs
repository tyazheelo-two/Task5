using Microsoft.EntityFrameworkCore;

namespace task5.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<User> Users { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Id)
                    .HasColumnType("uuid")
                    .ValueGeneratedOnAdd();
                entity.Property(u => u.Version)
                    .IsConcurrencyToken();
                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);
                entity.Property(u => u.PasswordHash)
                    .IsRequired();
                entity.Property(u => u.Status)
                    .IsRequired()
                    .HasMaxLength(20);
                entity.Property(u => u.PreviousStatus)
                    .HasMaxLength(20);
                entity.Property(u => u.CreatedAt)
                    .IsRequired();
                
            });

            modelBuilder.Entity<EmailVerificationToken>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Id)
                    .HasColumnType("uuid")
                    .ValueGeneratedOnAdd();
                entity.HasIndex(t => t.TokenHash)
                    .IsUnique();
                entity.Property(t => t.TokenHash)
                    .IsRequired()
                    .HasMaxLength(64);
                entity.Property(t => t.CreatedAt)
                    .IsRequired();
                entity.Property(t => t.ExpiresAt)
                    .IsRequired();
                entity.Property(t => t.UsedAt).IsConcurrencyToken();
                entity.HasOne(t => t.User)
                    .WithMany()
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PasswordResetToken>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Id)
                    .HasColumnType("uuid")
                    .ValueGeneratedOnAdd();
                entity.HasIndex(t => t.TokenHash).IsUnique();
                entity.Property(t => t.TokenHash)
                    .IsRequired()
                    .HasMaxLength(64);
                entity.Property(t => t.CreatedAt).IsRequired();
                entity.Property(t => t.ExpiresAt).IsRequired();
                entity.Property(t => t.UsedAt).IsConcurrencyToken();
                entity.HasOne(t => t.User)
                    .WithMany()
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
