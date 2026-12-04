using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class ContactSettingsConfiguration : IEntityTypeConfiguration<ContactSettings>
{
    public void Configure(EntityTypeBuilder<ContactSettings> builder)
    {
        builder.ToTable("ContactSettings");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.WhatsappDigits).IsRequired().HasMaxLength(32);
        builder.Property(s => s.WhatsappDisplay).IsRequired().HasMaxLength(64);
        builder.Property(s => s.PhoneE164).IsRequired().HasMaxLength(32);
        builder.Property(s => s.PhoneDisplay).IsRequired().HasMaxLength(64);
        builder.Property(s => s.Email).IsRequired().HasMaxLength(320);
        builder.Property(s => s.InstagramUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.FacebookUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.TiktokUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.XUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.UpdatedBy).HasMaxLength(256);
    }
}
