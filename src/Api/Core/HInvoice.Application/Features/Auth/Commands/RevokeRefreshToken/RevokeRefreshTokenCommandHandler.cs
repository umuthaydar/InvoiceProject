using HInvoice.Application.Abstractions.Repositories;
using HInvoice.Application.Abstractions.Services;
using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;

namespace HInvoice.Application.Features.Auth.Commands.RevokeRefreshToken;

internal sealed class RevokeRefreshTokenCommandHandler : ICommandHandler<RevokeRefreshTokenCommand>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;

    public RevokeRefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtService jwtService,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _jwtService.HashToken(request.RefreshToken);
        var token = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (token is null)
            return Result.Failure(Error.NotFound("Auth.TokenNotFound", "Yenileme jetonu bulunamadı."));

        if (token.IsRevoked) return Result.Success();

        token.Revoke(request.IpAddress ?? "Unknown");
        _refreshTokenRepository.Update(token);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
