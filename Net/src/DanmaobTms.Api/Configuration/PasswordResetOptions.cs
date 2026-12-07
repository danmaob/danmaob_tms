namespace DanmaobTms.Api.Configuration;

public sealed class PasswordResetOptions
{
    public const string SectionName = "PasswordReset";

    public string LinkBaseUrl { get; set; } = string.Empty;

    public int TokenMinutes { get; set; }
}
