using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class RentalApplicationConfiguration : IEntityTypeConfiguration<RentalApplication>
{
    public void Configure(EntityTypeBuilder<RentalApplication> builder)
    {
        builder.ToTable("RentalApplications");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ApplicantFirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.ApplicantLastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.PhoneNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.NationalId)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.EmployerName)
            .HasMaxLength(200);

        builder.Property(a => a.JobTitle)
            .HasMaxLength(100);

        builder.Property(a => a.AnnualIncome)
            .HasPrecision(18, 2);

        builder.Property(a => a.ReviewNotes)
            .HasMaxLength(1000);

        builder.Property(a => a.RejectionReason)
            .HasMaxLength(500);

        builder.HasOne(a => a.Property)
            .WithMany()
            .HasForeignKey(a => a.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Unit)
            .WithMany()
            .HasForeignKey(a => a.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.GeneratedTenant)
            .WithMany()
            .HasForeignKey(a => a.GeneratedTenantId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.GeneratedLease)
            .WithMany()
            .HasForeignKey(a => a.GeneratedLeaseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => a.Status);
        builder.HasIndex(a => a.Email);
    }
}
