using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class RentPaymentConfiguration : IEntityTypeConfiguration<RentPayment>
{
    public void Configure(EntityTypeBuilder<RentPayment> builder)
    {
        builder.ToTable("RentPayments");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.BillingPeriodStart)
            .IsRequired();

        builder.Property(r => r.BillingPeriodEnd)
            .IsRequired();

        builder.Property(r => r.DueDate)
            .IsRequired();

        builder.Property(r => r.ExpectedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.PaidAmount)
            .HasPrecision(18, 2)
            .IsRequired()
            .HasDefaultValue(0m);

        builder.Property(r => r.Balance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(r => r.PaymentMethod)
            .HasConversion<int>();

        builder.Property(r => r.TransactionReference)
            .HasMaxLength(100);

        builder.Property(r => r.ReceiptNumber)
            .HasMaxLength(100);

        builder.Property(r => r.Notes)
            .HasMaxLength(500);

        builder.HasIndex(r => new { r.LeaseId, r.DueDate });
        builder.HasIndex(r => new { r.Status, r.DueDate });

        builder.HasOne(r => r.Lease)
            .WithMany(l => l.RentPayments)
            .HasForeignKey(r => r.LeaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
