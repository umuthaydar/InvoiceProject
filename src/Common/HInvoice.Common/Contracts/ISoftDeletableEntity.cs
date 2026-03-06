namespace HInvoice.Common.Contracts;

public interface ISoftDeletableEntity<TId>
{
    bool IsDeleted { get; set; }
    TId DeletedBy { get; set; }
    DateTime? DeletedAt { get; set; }
}
