using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(t => t.Email);

        builder.Property(t => t.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(t => t.PhoneNumber);

        builder.Property(t => t.NationalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(t => t.NationalId);

        builder.Property(t => t.EmergencyContactName)
            .HasMaxLength(150);

        builder.Property(t => t.EmergencyContactPhone)
            .HasMaxLength(30);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.Notes)
            .HasMaxLength(1000);
    }
}
