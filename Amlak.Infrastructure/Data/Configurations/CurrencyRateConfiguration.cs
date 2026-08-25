using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Amlak.Domain.Entities;

namespace Amlak.Infrastructure.Data.Configurations;

public class CurrencyRateConfiguration : IEntityTypeConfiguration<CurrencyRate>
{
    public void Configure(EntityTypeBuilder<CurrencyRate> builder)
    {
        builder.ToTable("CurrencyRates");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.SourceCurrency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.TargetCurrency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.ExchangeRate)
            .HasPrecision(18, 6);

        builder.Property(c => c.Notes)
            .HasMaxLength(500);

        builder.HasIndex(c => new { c.SourceCurrency, c.TargetCurrency });
    }
}
