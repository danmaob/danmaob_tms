using System;

namespace DanmaobTms.Infrastructure.Localization;

public sealed class MessageLocalizationOptions
{
    public const string SectionName = "Localization";

    public string Path { get; set; } = "Localization";

    public string DefaultCulture { get; set; } = "es";

    public string[] SupportedCultures { get; set; } = Array.Empty<string>();

    public string ResolveFolder()
    {
        return System.IO.Path.IsPathRooted(Path) ? Path : System.IO.Path.Combine(AppContext.BaseDirectory, Path);
    }
}
