namespace HInvoice.Application.DTOs.Roles;

public sealed record RoleWithPermissionsDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required List<RolePermissionDto> Permissions { get; init; }
}
