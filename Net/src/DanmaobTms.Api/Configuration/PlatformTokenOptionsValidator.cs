using System;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class PlatformTokenOptionsValidator : IValidateOptions<PlatformTokenOptions>
{
    public const string AudienceVariable = "PlatformAuth__Audience";

    public const string AccessTokenMinutesVariable = "PlatformAuth__AccessTokenMinutes";

    private readonly IOptions<SessionTokenOptions> _sessionTokens;

    public PlatformTokenOptionsValidator(IOptions<SessionTokenOptions> sessionTokens)
    {
        _sessionTokens = sessionTokens;
    }

    public ValidateOptionsResult Validate(string? name, PlatformTokenOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + AudienceVariable);
        }

        if (string.Equals(options.Audience, _sessionTokens.Value.Audience, StringComparison.Ordinal))
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + AudienceVariable + " must differ from " + SessionTokenOptionsValidator.AudienceVariable);
        }

        if (options.AccessTokenMinutes <= 0)
        {
            return ValidateOptionsResult.Fail("Invalid configuration: " + AccessTokenMinutesVariable + " must be greater than zero");
        }

        return ValidateOptionsResult.Success;
    }
}
