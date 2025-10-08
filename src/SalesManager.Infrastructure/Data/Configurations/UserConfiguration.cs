using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesManager.Domain.Entities;

namespace SalesManager.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        builder.Property(e => e.Username).HasMaxLength(100).IsRequired();
        builder.Property(e => e.Email).HasMaxLength(200).IsRequired();
        builder.Property(e => e.FullName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Role).HasMaxLength(50).IsRequired();
        builder.Property(e => e.PasswordHash).IsRequired();
        builder.Property(e => e.CreatedAt).IsRequired();
        builder.Property(e => e.UpdatedAt).IsRequired(false);
        builder.HasIndex(e => e.Username).IsUnique();
        builder.HasIndex(e => e.Email).IsUnique();

        // Seed default user
        SeedDefaultUser(builder);
    }

    private void SeedDefaultUser(EntityTypeBuilder<User> builder)
    {
        var defaultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var seedDate = new DateTime(2025, 10, 7, 0, 0, 0, DateTimeKind.Utc);

        // Password hash for "123" generated with BCrypt
        var passwordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcfl7p92ldGxad68LJZdL17lhWy";

        builder.HasData(
            new User
            {
                Id = defaultUserId,
                Username = "darleidhein",
                PasswordHash = passwordHash,
                Email = "darleidhein@salesmanager.com",
                FullName = "Darlei Dhein",
                Role = "Admin",
                IsActive = true,
                CreatedAt = seedDate,
                UpdatedAt = null
            }
        );
    }
}
