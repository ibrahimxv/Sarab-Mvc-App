using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class FeedBackConfiguration : IEntityTypeConfiguration<FeedBack>
{
    public void Configure(EntityTypeBuilder<FeedBack> builder)
    {
        builder.Property(f => f.CustomerName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(f => f.Role)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Comment)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(f => f.ImageUrl)
            .IsRequired()
            .HasMaxLength(500);
    }
}

