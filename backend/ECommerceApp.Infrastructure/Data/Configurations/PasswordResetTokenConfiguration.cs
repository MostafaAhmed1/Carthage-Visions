using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Token)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.ResetCode)
            .HasMaxLength(6);

        builder.Property(p => p.ExpiryDate)
            .IsRequired();

        builder.Property(p => p.IsUsed)
            .HasDefaultValue(false);

        builder.Property(p => p.IsRevoked)
            .HasDefaultValue(false);

        builder.HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.Token)
            .IsUnique();

        builder.HasIndex(p => new { p.UserId, p.ResetCode })
            .HasDatabaseName("IX_PasswordResetTokens_UserId_ResetCode");

        builder.HasIndex(p => p.ExpiryDate)
            .HasDatabaseName("IX_PasswordResetTokens_ExpiryDate");
    }
}