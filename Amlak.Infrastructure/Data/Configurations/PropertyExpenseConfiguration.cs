using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class PropertyExpenseConfiguration : IEntityTypeConfiguration<PropertyExpense>
{
    public void Configure(EntityTypeBuilder<PropertyExpense> builder)
    {
        builder.ToTable("PropertyExpenses");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Category)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(e => e.ExpenseDate)
            .IsRequired();

        builder.Property(e => e.PaymentMethod)
            .HasConversion<int>();

        builder.Property(e => e.ReceiptUrl)
            .HasMaxLength(500);

        builder.Property(e => e.Notes)
            .HasMaxLength(1000);

        builder.HasOne(e => e.Property)
            .WithMany()
            .HasForeignKey(e => e.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Unit)
            .WithMany()
            .HasForeignKey(e => e.UnitId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(e => e.MaintenanceTicket)
            .WithMany()
            .HasForeignKey(e => e.MaintenanceTicketId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasOne(e => e.Vendor)
            .WithMany()
            .HasForeignKey(e => e.VendorId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        builder.HasIndex(e => e.PropertyId);
        builder.HasIndex(e => e.UnitId);
        builder.HasIndex(e => e.MaintenanceTicketId);
        builder.HasIndex(e => e.VendorId);
        builder.HasIndex(e => e.Category);
        builder.HasIndex(e => e.ExpenseDate);
    }
}
