using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class StorePaymentSettingsConfiguration : IEntityTypeConfiguration<StorePaymentSettings>
{
    public void Configure(EntityTypeBuilder<StorePaymentSettings> builder)
    {
        builder.ToTable("StorePaymentSettings");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.MerchantId).IsRequired().HasMaxLength(64);
        builder.Property(s => s.TerminalId).IsRequired().HasMaxLength(64);
        builder.Property(s => s.SecureHashKeyEncrypted).IsRequired().HasMaxLength(1024);
        builder.Property(s => s.BaseUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.CheckoutScriptUrl).IsRequired().HasMaxLength(512);
        builder.Property(s => s.PrimaryColor).IsRequired().HasMaxLength(32);
        builder.Property(s => s.ReturnUrl).IsRequired().HasMaxLength(2048);
        builder.Property(s => s.CancelUrl).IsRequired().HasMaxLength(2048);
        builder.Property(s => s.NotificationEmail).IsRequired().HasMaxLength(320)
            .HasDefaultValue("carthage.consult9@gmail.com");
        builder.Property(s => s.OrderNotificationsEnabled).HasDefaultValue(true);
        builder.Property(s => s.PaymentNotificationsEnabled).HasDefaultValue(true);
        builder.Property(s => s.LowStockNotificationsEnabled).HasDefaultValue(true);
        builder.Property(s => s.UpdatedBy).HasMaxLength(256);
    }
}
