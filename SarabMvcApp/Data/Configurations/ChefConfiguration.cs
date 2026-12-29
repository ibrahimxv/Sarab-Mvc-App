using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class ChefConfiguration : IEntityTypeConfiguration<Chef>
{
    public void Configure(EntityTypeBuilder<Chef> builder)
    {
        builder.Property(c => c.FullName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(c => c.Role)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.InstagramUrl)
            .HasMaxLength(300);

        builder.Property(c => c.FacebookUrl)
            .HasMaxLength(300);

        builder.Property(c => c.TwitterUrl)
            .HasMaxLength(300);
    }
}

