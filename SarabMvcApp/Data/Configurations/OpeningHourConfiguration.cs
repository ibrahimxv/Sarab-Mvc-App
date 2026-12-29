using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class OpeningHourConfiguration : IEntityTypeConfiguration<OpeningHour>
{
    public void Configure(EntityTypeBuilder<OpeningHour> builder)
    {
        builder.Property(o => o.DayRange)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.TimeRange)
            .IsRequired()
            .HasMaxLength(100);
    }
}

