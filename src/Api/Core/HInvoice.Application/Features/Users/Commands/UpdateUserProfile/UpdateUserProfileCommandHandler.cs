using HInvoice.Common.CQRS;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Users.Commands.UpdateUserProfile;

internal sealed class UpdateUserProfileCommandHandler : ICommandHandler<UpdateUserProfileCommand>
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public UpdateUserProfileCommandHandler(UserManager<User> userManager, RoleManager<Role> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<Result> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
            return Result.Failure(Error.NotFound("User.NotFound", "Kullanıcı bulunamadı."));

        if (user.Email != request.Email && await _userManager.FindByEmailAsync(request.Email) != null)
            return Result.Failure(Error.Validation("User.EmailExists", "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor."));

        if (user.UserName != request.UserName && await _userManager.FindByNameAsync(request.UserName) != null)
            return Result.Failure(Error.Validation("User.UserNameExists", "Bu kullanıcı adı zaten alınmış."));

        user.UserName = request.UserName;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Email = request.Email;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return Result.Failure(Error.Validation(updateResult.Errors.First().Code, updateResult.Errors.First().Description));

        if (request.RoleId != Guid.Empty)
        {
            var newRole = await _roleManager.FindByIdAsync(request.RoleId.ToString());
            if (newRole is null)
                return Result.Failure(Error.NotFound("Role.NotFound", "Atanmak istenen rol bulunamadı."));

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (!currentRoles.Contains(newRole.Name!))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                
                await _userManager.AddToRoleAsync(user, newRole.Name!);
                
                await _userManager.UpdateSecurityStampAsync(user);
            }
        }

        return Result.Success();
    }
}