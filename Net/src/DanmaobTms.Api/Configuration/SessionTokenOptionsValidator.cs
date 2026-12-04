using System.Text;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class SessionTokenOptionsValidator : IValidateOptions<SessionTokenOptions>
{
    public const string SigningKeyVariable = "Auth__SigningKey";

    public const string IssuerVariable = "Auth__Issuer";

    public const string AudienceVariable = "Auth__Audience";

    public const string AccessTokenMinutesVariable = "Auth__AccessTokenMinutes";

    public const string RefreshTokenDaysVariable = "Auth__RefreshTokenDays";

    public const string MaxFailedLoginAttemptsVariable = "Auth__MaxFailedLoginAttempts";

    public const string LockoutMinutesVariable = "Auth__LockoutMinutes";

    public const int MinimumSigningKeyBytes = 32;

    public ValidateOptionsResult Validate(string? name, SessionTokenOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.SigningKey))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + SigningKeyVariable);
        }
        if (Encoding.UTF8.GetByteCount(options.SigningKey) < MinimumSigningKeyBytes)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + SigningKeyVariable + " must have at least 32 bytes");
        }
        if (string.IsNullOrWhiteSpace(options.Issuer))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + IssuerVariable);
        }
        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + AudienceVariable);
        }
        if (options.AccessTokenMinutes <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + AccessTokenMinutesVariable + " must be greater than zero");
        }
        if (options.RefreshTokenDays <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + RefreshTokenDaysVariable + " must be greater than zero");
        }
        if (options.MaxFailedLoginAttempts <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + MaxFailedLoginAttemptsVariable + " must be greater than zero");
        }
        if (options.LockoutMinutes <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + LockoutMinutesVariable + " must be greater than zero");
        }
        return ValidateOptionsResult.Success;
    }
}
