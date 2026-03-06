namespace HInvoice.Application.DTOs.Roles;

public sealed record RoleDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public bool IsSystemRole { get; init; }
    public DateTime CreatedAt { get; init; }
}
