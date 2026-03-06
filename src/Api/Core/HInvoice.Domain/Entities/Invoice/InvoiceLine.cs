using HInvoice.Common.Primitives;
using HInvoice.Domain.Entities.Lookup;

namespace HInvoice.Domain.Entities.Invoice;

public class InvoiceLine : AuditableEntity<Guid>
{
    public Guid InvoiceId { get; set; }
    
    public required string ItemName { get; set; }

    public string? Description { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Total => Quantity * UnitPrice;

    public Guid UnitTypeId { get; set; }
    public Guid CurrencyId { get; set; }

    public virtual Invoice Invoice { get; set; } = null!;
    public virtual UnitType UnitType { get; set; } = null!;
    public virtual Currency Currency { get; set; } = null!;
}
