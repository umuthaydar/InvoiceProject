using HInvoice.Common.Persistence.Configurations;
using HInvoice.Domain.Entities.Lookup;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Lookup;

public class CurrencyConfiguration : EntityConfiguration<Currency, Guid>
{
    public override void Configure(EntityTypeBuilder<Currency> builder)
    {
        base.Configure(builder);

        builder.ToTable("currencies");

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(c => c.Code)
            .IsUnique()
            .HasDatabaseName("ix_currencies_code");

        builder.HasData(SeedData.Currencies);
    }
}
