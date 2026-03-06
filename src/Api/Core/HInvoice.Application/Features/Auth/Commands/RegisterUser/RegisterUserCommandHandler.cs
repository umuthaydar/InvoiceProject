using HInvoice.Common.CQRS;
using HInvoice.Common.Persistence.UnitOfWork;
using HInvoice.Common.Results;
using HInvoice.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace HInvoice.Application.Features.Auth.Commands.RegisterUser;

internal sealed class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, Guid>
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userManager.FindByEmailAsync(request.Email) is not null)
            return Result.Failure<Guid>(Error.Validation("User.EmailExists", "Bu e-posta adresi zaten kullanımda."));

        if (await _userManager.FindByNameAsync(request.Username) is not null)
            return Result.Failure<Guid>(Error.Validation("User.UsernameExists", "Bu kullanıcı adı zaten alınmış."));

        var role = await _roleManager.FindByIdAsync(request.RoleId.ToString());
        if (role is null)
            return Result.Failure<Guid>(Error.NotFound("Role.NotFound", "Belirtilen yetki rolü sistemde bulunamadı."));
        
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Username,
            IsActive = true,
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            var firstError = createResult.Errors.First();
            return Result.Failure<Guid>(Error.Validation("User.CreationFailed", firstError.Description));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role.Name!);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            var firstError = roleResult.Errors.First();
            return Result.Failure<Guid>(Error.Validation("Role.AssignmentFailed", "Kullanıcı oluşturuldu ancak rol atanamadı: " + firstError.Description));
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(user.Id);
    }
}
