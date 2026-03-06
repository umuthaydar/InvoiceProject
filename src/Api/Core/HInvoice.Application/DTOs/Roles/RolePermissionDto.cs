namespace HInvoice.Application.DTOs.Roles;

public sealed record RolePermissionDto
{
    public int Id { get; init; }
    public string? ClaimType { get; init; }
    public string? ClaimValue { get; init; }
    public DateTime CreatedAt { get; init; }
}
