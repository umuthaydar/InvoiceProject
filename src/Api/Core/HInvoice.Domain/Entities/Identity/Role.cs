using HInvoice.Common.Contracts;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Domain.Entities.Identity;

public class Role : IdentityRole<Guid> , IAuditableEntity
{
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<RoleClaim> RoleClaims { get; set; } = new List<RoleClaim>();

    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
}
