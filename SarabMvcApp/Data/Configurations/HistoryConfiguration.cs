using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class HistoryConfiguration : IEntityTypeConfiguration<History>
{
    public void Configure(EntityTypeBuilder<History> builder)
    {
        builder.Property(h => h.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(h => h.Description)
            .IsRequired()
            .HasMaxLength(1000);
    }
}

