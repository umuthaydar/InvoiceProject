using HInvoice.Common.Contracts;
using Microsoft.EntityFrameworkCore.ValueGeneration;

namespace HInvoice.Common.Primitives;

public abstract class Entity<TId> : IEntity<TId> where TId : notnull
{
    public TId Id { get; init; }

    protected Entity( ) 
    {
        if (typeof(TId) == typeof(Guid))
        {
            var generator = new SequentialGuidValueGenerator();
            Id = (TId)(object)generator.Next(null!);
        }
        else
        {
            Id = default!;
        }
    }
}