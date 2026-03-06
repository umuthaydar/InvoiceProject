namespace HInvoice.Common.Services;

public interface ICurrentUser
{
    Guid UserId { get; }
    string Email { get; }
    string? DisplayName { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsAuthenticated { get; }

    bool IsInRole(string role);
    string? GetClaimValue(string claimType);
}

public sealed class SystemUser : ICurrentUser
{
    public static readonly SystemUser Instance = new();

    public Guid UserId => Guid.Empty;

    public string Email => "system@hinvoice.local"; 
    public string? DisplayName => "System";
    public IReadOnlyList<string> Roles => ["System"];
    public bool IsAuthenticated => false;

    public bool IsInRole(string role) => role == "System";
    public string? GetClaimValue(string claimType) => null;

    private SystemUser() { }
}