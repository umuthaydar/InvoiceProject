using HInvoice.Common.Contracts;

namespace HInvoice.Common.Primitives;

public abstract class AuditableEntity<TId> : Entity<TId>, IAuditableEntity 
    where TId : notnull
{
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
}
