namespace DanmaobTms.Infrastructure.Email;

public sealed class LocalEmailOptions
{
    public const string SectionName = "Email";

    public string OutboxPath { get; set; } = string.Empty;
}
