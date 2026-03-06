using HInvoice.Common.Persistence.Configurations;
using HInvoice.Domain.Entities.Invoice;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Invoice;

public class CustomerConfiguration : EntityConfiguration<Customer, Guid>
{
    public override void Configure(EntityTypeBuilder<Customer> builder)
    {
        base.Configure(builder);

        builder.ToTable("customers");

        builder.Property(c => c.TaxNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(c => c.Address)
            .HasMaxLength(500);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(c => c.TaxNumber)
            .IsUnique()
            .HasDatabaseName("ix_customers_tax_number");

        builder.HasIndex(c => c.Email)
            .IsUnique()
            .HasDatabaseName("ix_customers_email");

        builder.HasMany(c => c.Invoices)
            .WithOne(i => i.Customer)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.Customers);
    }
}