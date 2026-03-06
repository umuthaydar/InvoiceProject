using HInvoice.Common.Persistence.Configurations;
using HInvoice.Domain.Entities.Invoice;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Invoice;

public class InvoiceLineConfiguration : EntityConfiguration<InvoiceLine, Guid>
{
    public override void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
        base.Configure(builder);

        builder.ToTable("invoice_lines");

        builder.Property(l => l.ItemName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(l => l.Description)
            .HasMaxLength(500);

        builder.Property(l => l.Quantity)
            .HasPrecision(18, 4);

        builder.Property(l => l.UnitPrice)
            .HasPrecision(18, 2);

        builder.Ignore(l => l.Total);
        
        builder.HasOne(l => l.Invoice)
            .WithMany(i => i.InvoiceLines)
            .HasForeignKey(l => l.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(l => l.UnitType)
            .WithMany()
            .HasForeignKey(l => l.UnitTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Currency)
            .WithMany()
            .HasForeignKey(l => l.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(l => l.InvoiceId)
            .HasDatabaseName("ix_invoice_lines_invoice_id");

        builder.HasIndex(l => l.UnitTypeId)
            .HasDatabaseName("ix_invoice_lines_unit_type_id");

        builder.HasIndex(l => l.CurrencyId)
            .HasDatabaseName("ix_invoice_lines_currency_id");

        builder.HasData(SeedData.InvoiceLines);
    }
}
