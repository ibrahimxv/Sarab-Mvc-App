using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class MenuItemTagConfiguration : IEntityTypeConfiguration<MenuItemTag>
{
    public void Configure(EntityTypeBuilder<MenuItemTag> builder)
    {
        builder.HasOne(mt => mt.MenuItem)
            .WithMany()
            .HasForeignKey(mt => mt.MenuItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mt => mt.Tag)
            .WithMany(t => t.menuItemTags)
            .HasForeignKey(mt => mt.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(mt => new { mt.MenuItemId, mt.TagId })
            .IsUnique();
    }
}

