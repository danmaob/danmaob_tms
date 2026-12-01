using System.IO;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Files;

public sealed class LocalFileStorageOptionsValidator : IValidateOptions<LocalFileStorageOptions>
{
    public const string RootPathVariable = "FileStorage__RootPath";

    public const string MaxFileSizeBytesVariable = "FileStorage__MaxFileSizeBytes";

    public ValidateOptionsResult Validate(string? name, LocalFileStorageOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.RootPath))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + RootPathVariable);
        }

        if (!Path.IsPathFullyQualified(options.RootPath))
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + RootPathVariable + " must be an absolute path");
        }

        if (options.MaxFileSizeBytes <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + MaxFileSizeBytesVariable + " must be greater than zero");
        }

        return ValidateOptionsResult.Success;
    }
}
