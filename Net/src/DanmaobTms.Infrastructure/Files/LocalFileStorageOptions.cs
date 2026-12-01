namespace DanmaobTms.Infrastructure.Files;

public sealed class LocalFileStorageOptions
{
    public const string SectionName = "FileStorage";

    public string RootPath { get; set; } = string.Empty;

    public long MaxFileSizeBytes { get; set; } = 10485760;
}
