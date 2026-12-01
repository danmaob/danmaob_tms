using System.IO;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Email;

public sealed class LocalEmailOptionsValidator : IValidateOptions<LocalEmailOptions>
{
    public const string OutboxPathVariable = "Email__OutboxPath";

    public ValidateOptionsResult Validate(string? name, LocalEmailOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.OutboxPath))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + OutboxPathVariable);
        }

        if (!Path.IsPathFullyQualified(options.OutboxPath))
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + OutboxPathVariable + " must be an absolute path");
        }

        return ValidateOptionsResult.Success;
    }
}
