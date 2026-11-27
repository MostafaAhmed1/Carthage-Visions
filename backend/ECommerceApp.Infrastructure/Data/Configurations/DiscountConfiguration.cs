using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.Value)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(d => d.Type)
            .IsRequired();

        builder.Property(d => d.StartDate)
            .IsRequired();

        builder.Property(d => d.EndDate)
            .IsRequired();

        builder.Property(d => d.MaxUsageCount)
            .IsRequired(false);

        builder.Property(d => d.UsedCount)
            .HasDefaultValue(0);

        builder.Property(d => d.MinimumOrderAmount)
            .HasColumnType("decimal(18,2)")
            .HasPrecision(18, 2)
            .HasDefaultValue((decimal?)0m);

        builder.Property(d => d.IsActive)
            .HasDefaultValue(true);

        builder.HasMany(d => d.Orders)
            .WithOne(o => o.Discount)
            .HasForeignKey(o => o.DiscountId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}