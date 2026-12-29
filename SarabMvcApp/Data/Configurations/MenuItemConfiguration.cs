using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.Price)
            .HasPrecision(18, 2);

        builder.Property(m => m.OldPrice)
            .HasPrecision(18, 2);

        builder.Property(m => m.Badge)
            .HasMaxLength(50);

        builder.Property(m => m.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(m => m.category)
            .WithMany(c => c.MenuItems)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

