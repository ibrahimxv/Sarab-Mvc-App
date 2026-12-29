using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class ShowCaseConfiguration : IEntityTypeConfiguration<ShowCase>
{
    public void Configure(EntityTypeBuilder<ShowCase> builder)
    {
        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);
    }
}

