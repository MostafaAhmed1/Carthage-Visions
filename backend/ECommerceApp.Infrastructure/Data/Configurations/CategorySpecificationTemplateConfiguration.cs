using ECommerceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceApp.Infrastructure.Data.Configurations;

public class CategorySpecificationTemplateConfiguration : IEntityTypeConfiguration<CategorySpecificationTemplate>
{
    public void Configure(EntityTypeBuilder<CategorySpecificationTemplate> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(x => x.Unit)
            .HasMaxLength(20);
            
        builder.Property(x => x.IsRequired)
            .IsRequired();
            
        builder.Property(x => x.DisplayOrder)
            .IsRequired();
            
        builder.Property(x => x.CategoryId)
            .IsRequired();
            
        // Configure relationship with Category
        builder.HasOne(x => x.Category)
            .WithMany(x => x.SpecificationTemplates)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Create index for better performance
        builder.HasIndex(x => new { x.CategoryId, x.DisplayOrder });
        builder.HasIndex(x => x.CategoryId);
    }
}