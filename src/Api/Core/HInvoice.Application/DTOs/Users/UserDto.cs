namespace HInvoice.Application.DTOs.Users;


public sealed record UserDto
{
    public required Guid UserId { get; init; }
    public required string UserName { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public bool IsActive { get; init; }
    public bool SystemGenerated { get; init; }
    public DateTime CreatedAt { get; init; }
    public Guid CreatedBy { get; init; }
    public DateTime? LastModifiedAt { get; init; }
    public Guid? LastModifiedBy { get; init; }
    public Guid RoleId { get; init; }
}
