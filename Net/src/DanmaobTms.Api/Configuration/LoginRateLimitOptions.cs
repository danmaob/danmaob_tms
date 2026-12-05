namespace DanmaobTms.Api.Configuration;

public sealed class LoginRateLimitOptions
{
    public const string SectionName = "LoginRateLimit";

    public int PermitLimit { get; set; }

    public int WindowSeconds { get; set; }
}
