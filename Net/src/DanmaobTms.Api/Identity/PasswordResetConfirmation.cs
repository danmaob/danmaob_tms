namespace DanmaobTms.Api.Identity;

public sealed record PasswordResetConfirmation(string? Token, string? NewPassword);
