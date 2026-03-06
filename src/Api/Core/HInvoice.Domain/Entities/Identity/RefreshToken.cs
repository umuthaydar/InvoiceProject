using HInvoice.Domain.Enums.Identity;
using HInvoice.Common.Primitives;

namespace HInvoice.Domain.Entities.Identity;

public class RefreshToken : Entity<Guid>
{
    public Guid UserId { get; set; }
    public required string TokenHash { get; set; }
    public Guid TokenFamily { get; set; } 
    public DateTimeOffset ExpiresAt { get; set; }
    public required string CreatedByIp { get; set; }
    public string? UserAgent { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public Guid? ReplacedByTokenId { get; set; }

    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsActive => !IsRevoked && !IsExpired;

    public virtual User User { get; set; } = null!;

    public void Revoke(string ipAddress)
    {
        RevokedAt = DateTimeOffset.UtcNow;
    }

    public RefreshToken Rotate(string newTokenHash, string ipAddress, string? userAgent, DateTimeOffset newExpiresAt)
    {
        var nextToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = this.UserId,
            TokenHash = newTokenHash,
            TokenFamily = this.TokenFamily,
            ExpiresAt = newExpiresAt,
            CreatedByIp = ipAddress,
            UserAgent = userAgent
        };

        Revoke(ipAddress);
        ReplacedByTokenId = nextToken.Id;

        return nextToken;
    }
}
