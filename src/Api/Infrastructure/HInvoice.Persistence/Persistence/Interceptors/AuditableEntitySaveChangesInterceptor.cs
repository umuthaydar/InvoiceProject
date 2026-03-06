using HInvoice.Common.Contracts;
using HInvoice.Common.Primitives;
using HInvoice.Common.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HInvoice.Persistence.Persistence.Interceptors;

public sealed class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUser _currentUser;

    public AuditableEntitySaveChangesInterceptor(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        UpdateAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateAuditFields(DbContext? context)
    {
        if (context is null) return;

        var utcNow = DateTime.UtcNow;
        var actorId = _currentUser.IsAuthenticated
            ? _currentUser.UserId
            : SystemUser.Instance.UserId;

        foreach (var entry in context.ChangeTracker.Entries<HInvoice.Common.Contracts.IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(nameof(IAuditableEntity.CreatedAt)).CurrentValue = utcNow;
                entry.Property(nameof(IAuditableEntity.CreatedBy)).CurrentValue = actorId;
                entry.Property(nameof(IAuditableEntity.LastModifiedAt)).CurrentValue = utcNow;
                entry.Property(nameof(IAuditableEntity.LastModifiedBy)).CurrentValue = actorId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(IAuditableEntity.CreatedAt)).IsModified = false;
                entry.Property(nameof(IAuditableEntity.CreatedBy)).IsModified = false;

                entry.Property(nameof(IAuditableEntity.LastModifiedAt)).CurrentValue = utcNow;
                entry.Property(nameof(IAuditableEntity.LastModifiedBy)).CurrentValue = actorId;
            }
        }
    }

}
