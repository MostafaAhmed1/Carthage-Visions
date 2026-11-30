using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Sid)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(s => s.Role)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(s => s.Lang)
            .IsRequired()
            .HasMaxLength(8);

        builder.Property(s => s.Revision)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(s => s.ExpiresAt)
            .IsRequired();

        builder.HasIndex(s => s.Sid).IsUnique();
        builder.HasIndex(s => s.UserId);

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
