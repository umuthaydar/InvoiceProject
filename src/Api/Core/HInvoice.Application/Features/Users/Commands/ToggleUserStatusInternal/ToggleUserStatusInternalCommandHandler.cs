using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Users.Commands.ToggleUserStatusInternal;

internal sealed class ToggleUserStatusInternalCommandHandler : ICommandHandler<ToggleUserStatusInternalCommand>
{
    private readonly UserManager<User> _userManager;

    public ToggleUserStatusInternalCommandHandler(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result> Handle(ToggleUserStatusInternalCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return Result.Failure(Error.NotFound("User.NotFound", "Kullanıcı bulunamadı."));

        user.IsActive = request.IsActive;

        var result = await _userManager.UpdateAsync(user);
        
        return result.Succeeded 
            ? Result.Success() 
            : Result.Failure(Error.Validation("User.ToggleFailed", "Kullanıcı durumu güncellenemedi."));
    }
}
