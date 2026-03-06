using HInvoice.Domain.Entities.Identity;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Identity;

public class RoleClaimConfiguration : IEntityTypeConfiguration<RoleClaim>
{
    public void Configure(EntityTypeBuilder<RoleClaim> builder)
    {
        builder.ToTable("RoleClaims");

        builder.Property(rc => rc.ClaimType)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(rc => rc.ClaimValue)
            .HasMaxLength(1024);

        builder.HasIndex(rc => rc.RoleId);

        builder.HasIndex(rc => new { rc.ClaimType, rc.ClaimValue });

        builder.HasOne(rc => rc.Role)
            .WithMany(r => r.RoleClaims)
            .HasForeignKey(rc => rc.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}