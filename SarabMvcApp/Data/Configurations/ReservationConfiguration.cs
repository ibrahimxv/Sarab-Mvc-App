using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SarabMvcApp.Models;

namespace SarabMvcApp.Data.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.Property(r => r.FullName)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(r => r.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.GuestCount)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(r => r.Time)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.SpecialRequests)
            .HasMaxLength(1000);
    }
}

