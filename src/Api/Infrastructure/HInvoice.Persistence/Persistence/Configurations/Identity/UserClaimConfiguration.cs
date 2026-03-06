using HInvoice.Domain.Entities.Identity;
using HInvoice.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Persistence.Configurations.Identity;

public class UserClaimConfiguration : IEntityTypeConfiguration<UserClaim>
{
    public void Configure(EntityTypeBuilder<UserClaim> builder)
    {
        builder.ToTable("UserClaims");

        builder.Property(uc => uc.ClaimType)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(uc => uc.ClaimValue)
            .HasMaxLength(1024);

        builder.HasIndex(uc => uc.UserId);
        
        builder.HasIndex(uc => new { uc.ClaimType, uc.ClaimValue });

        builder.HasOne(uc => uc.User)
            .WithMany(u => u.UserClaims)
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
