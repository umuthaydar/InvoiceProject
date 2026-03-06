using Microsoft.AspNetCore.Identity;

namespace HInvoice.Domain.Entities.Identity;

public class RoleClaim : IdentityRoleClaim<Guid>
{
    public virtual Role Role { get; set; } = null!;
}
