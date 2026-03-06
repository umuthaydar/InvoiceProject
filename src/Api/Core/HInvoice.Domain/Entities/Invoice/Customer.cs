using HInvoice.Common.Primitives;

namespace HInvoice.Domain.Entities.Invoice;

public class Customer : AuditableEntity<Guid>
{
    public required string TaxNumber { get; set; }
    public required string Title { get; set; }
    public string? Address { get; set; }
    public required string Email { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
