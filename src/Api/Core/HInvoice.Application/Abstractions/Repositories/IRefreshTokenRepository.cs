using HInvoice.Common.Persistence.Repositories;
using HInvoice.Domain.Entities.Identity;

namespace HInvoice.Application.Abstractions.Repositories;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken, Guid>
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task RevokeAllUserTokensAsync(Guid userId, string ipAddress, CancellationToken cancellationToken = default);

    Task RevokeFamilyAsync(Guid tokenFamily, string ipAddress, CancellationToken cancellationToken = default);
}
