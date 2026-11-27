using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ps => ps.Value)
            .HasMaxLength(500);

        builder.Property(ps => ps.Unit)
            .HasMaxLength(50);

        builder.Property(ps => ps.DisplayOrder)
            .HasDefaultValue(0);

        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.Specifications)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ps => new { ps.ProductId, ps.DisplayOrder })
            .HasDatabaseName("IX_ProductSpecification_ProductId_DisplayOrder");
    }
}