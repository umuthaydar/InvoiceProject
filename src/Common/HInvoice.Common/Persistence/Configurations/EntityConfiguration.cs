using HInvoice.Common.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HInvoice.Common.Persistence.Configurations;

public abstract class EntityConfiguration<TEntity, TId> : IEntityTypeConfiguration<TEntity>
    where TEntity : Entity<TId>
    where TId : notnull
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);

        if (typeof(TId) == typeof(Guid))
        {
            builder.Property("Id")
                .HasColumnType("uniqueidentifier")
                .ValueGeneratedNever();
        }

        if (typeof(AuditableEntity<TId>).IsAssignableFrom(typeof(TEntity)))
        {
            builder.Property(nameof(AuditableEntity<TId>.CreatedAt))
                .IsRequired()
                .HasColumnType("datetime2(7)");

            builder.Property(nameof(AuditableEntity<TId>.CreatedBy))
                .IsRequired()
                .HasColumnType("uniqueidentifier");

            builder.Property(nameof(AuditableEntity<TId>.LastModifiedAt))
                .HasColumnType("datetime2(7)");

            builder.Property(nameof(AuditableEntity<TId>.LastModifiedBy))
                .HasColumnType("uniqueidentifier");

            builder.HasIndex(
                    nameof(AuditableEntity<TId>.CreatedBy),
                    nameof(AuditableEntity<TId>.CreatedAt))
                .HasDatabaseName($"ix_{typeof(TEntity).Name.ToLowerInvariant()}_created_by_at");
        }
    }
}
