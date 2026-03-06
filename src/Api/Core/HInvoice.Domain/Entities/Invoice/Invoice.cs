using HInvoice.Common.Primitives;

namespace HInvoice.Domain.Entities.Invoice;

public class Invoice : AuditableEntity<Guid>
{
    public required string InvoiceNumber { get; set; }

    public DateTimeOffset InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public Guid CustomerId { get; set; }

    public virtual Customer Customer { get; set; } = null!;
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
}
