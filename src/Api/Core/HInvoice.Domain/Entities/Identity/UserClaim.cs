using Microsoft.AspNetCore.Identity;

namespace HInvoice.Domain.Entities.Identity;

public class UserClaim : IdentityUserClaim<Guid>
{
    public virtual User User { get; set; } = null!;
}
