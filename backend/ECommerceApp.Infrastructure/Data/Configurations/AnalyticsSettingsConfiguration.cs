using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class AnalyticsSettingsConfiguration : IEntityTypeConfiguration<AnalyticsSettings>
{
    public void Configure(EntityTypeBuilder<AnalyticsSettings> builder)
    {
        builder.ToTable("AnalyticsSettings");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.AnalyticsEnabled).HasDefaultValue(true);
        builder.Property(s => s.Ga4MeasurementId).IsRequired().HasMaxLength(32);
        builder.Property(s => s.MetaPixelId).IsRequired().HasMaxLength(32);
        builder.Property(s => s.MetaCapiEnabled).HasDefaultValue(false);
        builder.Property(s => s.MetaCapiTokenEncrypted).IsRequired().HasMaxLength(2048);
        builder.Property(s => s.MetaTestEventCode).IsRequired().HasMaxLength(128);
        builder.Property(s => s.GoogleAdsConversionId).IsRequired().HasMaxLength(64);
        builder.Property(s => s.GoogleAdsDeveloperTokenEncrypted).IsRequired().HasMaxLength(2048);
        builder.Property(s => s.UpdatedBy).HasMaxLength(256);
    }
}
