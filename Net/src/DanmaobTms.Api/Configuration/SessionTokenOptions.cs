namespace DanmaobTms.Api.Configuration;

public sealed class SessionTokenOptions
{
    public const string SectionName = "Auth";

    public string SigningKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; }

    public int RefreshTokenDays { get; set; }

    public int MaxFailedLoginAttempts { get; set; }

    public int LockoutMinutes { get; set; }
}
