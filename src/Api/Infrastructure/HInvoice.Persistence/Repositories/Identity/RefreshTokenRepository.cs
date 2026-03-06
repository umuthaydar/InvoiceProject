using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Common.Persistence.Repositories;
using HInvoice.Domain.Entities.Identity;
using HInvoice.Domain.Enums.Identity;
using HInvoice.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HInvoice.Persistence.Repositories.Identity;

public class RefreshTokenRepository : GenericRepository<RefreshToken, Guid>, IRefreshTokenRepository
{
    private readonly HInvoiceDbContext _dbContext;

    public RefreshTokenRepository(HInvoiceDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<RefreshToken>()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    }

    public async Task RevokeAllUserTokensAsync(Guid userId, string ipAddress, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<RefreshToken>()
            .Where(t => t.UserId == userId && t.RevokedAt == null && t.ExpiresAt > DateTimeOffset.UtcNow)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAt, DateTimeOffset.UtcNow),
                cancellationToken);
    }

    public async Task RevokeFamilyAsync(Guid familyId, string ipAddress, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<RefreshToken>()
            .Where(t => t.TokenFamily == familyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAt, DateTimeOffset.UtcNow),
                cancellationToken);
    }
}
