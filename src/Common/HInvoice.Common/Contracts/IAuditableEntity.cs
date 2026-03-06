namespace HInvoice.Common.Contracts;

public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    Guid CreatedBy { get; set; }
    DateTime? LastModifiedAt { get; set; }
    Guid? LastModifiedBy { get; set; }
}