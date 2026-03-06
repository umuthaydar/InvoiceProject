using HInvoice.Common.Persistence.Configurations;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Invoice;

public class InvoiceConfiguration : EntityConfiguration<HInvoice.Domain.Entities.Invoice.Invoice, Guid>
{
    public override void Configure(EntityTypeBuilder<HInvoice.Domain.Entities.Invoice.Invoice> builder)
    {
        base.Configure(builder);

        builder.ToTable("invoices");

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.InvoiceDate)
            .IsRequired()
            .HasColumnType("datetimeoffset");

        builder.Property(i => i.TotalAmount)
            .HasPrecision(18, 2);

        builder.HasIndex(i => i.InvoiceNumber)
            .IsUnique()
            .HasDatabaseName("ix_invoices_invoice_number");

        builder.HasIndex(i => i.CustomerId)
            .HasDatabaseName("ix_invoices_customer_id");

        builder.HasData(SeedData.Invoices);
    }
}
