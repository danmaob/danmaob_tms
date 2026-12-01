using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public const string ConnectionStringVariable = "ConnectionStrings__DanmaobTms";

    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + ConnectionStringVariable);
        }

        return ValidateOptionsResult.Success;
    }
}
