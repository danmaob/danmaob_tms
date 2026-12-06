namespace DanmaobTms.Domain.Identity;

public enum SecurityEventType
{
    LoginSucceeded = 1,
    LoginFailed = 2,
    LockedOut = 3,
    RefreshTokenReused = 4,
    LoggedOut = 5,
    PasswordResetRequested = 6,
    PasswordReset = 7
}
