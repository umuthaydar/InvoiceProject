using HInvoice.Common.Persistence.Configurations;
using HInvoice.Domain.Entities.Lookup;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Lookup;

public class UnitTypeConfiguration : EntityConfiguration<UnitType, Guid>
{
    public override void Configure(EntityTypeBuilder<UnitType> builder)
    {
        base.Configure(builder);

        builder.ToTable("unit_types");

        builder.Property(u => u.Code)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(u => u.Code)
            .IsUnique()
            .HasDatabaseName("ix_unit_types_code");

        builder.HasData(SeedData.UnitTypes);
    }
}
