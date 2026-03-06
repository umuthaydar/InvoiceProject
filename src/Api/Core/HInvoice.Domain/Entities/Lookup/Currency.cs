using HInvoice.Common.Primitives;

namespace HInvoice.Domain.Entities.Lookup;

public class Currency : Entity<Guid>
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}
