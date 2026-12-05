using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class LoginRateLimitOptionsValidator : IValidateOptions<LoginRateLimitOptions>
{
    public const string PermitLimitVariable = "LoginRateLimit__PermitLimit";

    public const string WindowSecondsVariable = "LoginRateLimit__WindowSeconds";

    public ValidateOptionsResult Validate(string? name, LoginRateLimitOptions options)
    {
        if (options.PermitLimit <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + PermitLimitVariable + " must be greater than zero");
        }

        if (options.WindowSeconds <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + WindowSecondsVariable + " must be greater than zero");
        }

        return ValidateOptionsResult.Success;
    }
}
