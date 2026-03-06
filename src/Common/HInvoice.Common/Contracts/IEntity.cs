namespace HInvoice.Common.Contracts;

public interface IEntity<TId>
{
    TId Id { get; init; }
}
