namespace HInvoice.Domain.Enums.Identity;

public enum RefreshTokenRevokeReason
{
    Rotated = 1,

    Logout = 2,

    PasswordChanged = 3,

    AdminRevoked = 4,

    SecurityConcern = 5,

    ReplayDetected = 6,

    UserDeactivated = 7,

    Expired = 8,
    SecurityStampChanged = 9
}
