using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("Vendors");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(v => v.ContactPerson)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(v => v.PhoneNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(v => v.Specialty)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(v => v.Rating)
            .HasPrecision(3, 2)
            .IsRequired()
            .HasDefaultValue(5.0m);

        builder.Property(v => v.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(v => v.Address)
            .HasMaxLength(300);

        builder.Property(v => v.TaxNumber)
            .HasMaxLength(50);

        builder.Property(v => v.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(v => v.Email);
        builder.HasIndex(v => v.Specialty);
        builder.HasIndex(v => v.IsActive);
    }
}
