using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.UnitNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(u => new { u.PropertyId, u.UnitNumber })
            .IsUnique();

        builder.Property(u => u.Type)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(u => u.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(u => u.Floor)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(u => u.SizeSqFt)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(u => u.Bedrooms)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.Bathrooms)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(u => u.AskingRent)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(u => u.Description)
            .HasMaxLength(1000);

        builder.Property(u => u.Amenities)
            .HasMaxLength(1000);

        builder.Property(u => u.ImageUrl)
            .HasMaxLength(500);

        builder.HasOne(u => u.Property)
            .WithMany(p => p.Units)
            .HasForeignKey(u => u.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
