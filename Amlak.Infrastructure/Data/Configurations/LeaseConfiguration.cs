using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class LeaseConfiguration : IEntityTypeConfiguration<Lease>
{
    public void Configure(EntityTypeBuilder<Lease> builder)
    {
        builder.ToTable("Leases");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.StartDate)
            .IsRequired();

        builder.Property(l => l.EndDate)
            .IsRequired();

        builder.Property(l => l.MonthlyRent)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.SecurityDeposit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.PaymentDueDay)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(l => l.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(l => l.Terms)
            .HasMaxLength(2000);

        builder.Property(l => l.DocumentUrl)
            .HasMaxLength(500);

        builder.Property(l => l.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(l => new { l.UnitId, l.Status });
        builder.HasIndex(l => new { l.TenantId, l.Status });

        builder.HasOne(l => l.Unit)
            .WithMany(u => u.Leases)
            .HasForeignKey(l => l.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Tenant)
            .WithMany(t => t.Leases)
            .HasForeignKey(l => l.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
