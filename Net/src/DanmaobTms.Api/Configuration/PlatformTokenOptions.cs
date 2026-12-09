namespace DanmaobTms.Api.Configuration;

public sealed class PlatformTokenOptions
{
    public const string SectionName = "PlatformAuth";

    public string Audience { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; }
}
