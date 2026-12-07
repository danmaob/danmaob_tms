using System;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class PasswordResetOptionsValidator : IValidateOptions<PasswordResetOptions>
{
    public const string LinkBaseUrlVariable = "PasswordReset__LinkBaseUrl";

    public const string TokenMinutesVariable = "PasswordReset__TokenMinutes";

    public ValidateOptionsResult Validate(string? name, PasswordResetOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.LinkBaseUrl))
            return ValidateOptionsResult.Fail("Missing required configuration: " + LinkBaseUrlVariable);

        Uri.TryCreate(options.LinkBaseUrl, UriKind.Absolute, out Uri? address);

        if (address is null)
            return ValidateOptionsResult.Fail("Invalid configuration: " + LinkBaseUrlVariable + " must be an absolute http or https address");

        if (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps)
            return ValidateOptionsResult.Fail("Invalid configuration: " + LinkBaseUrlVariable + " must be an absolute http or https address");

        if (options.TokenMinutes <= 0)
            return ValidateOptionsResult.Fail("Invalid configuration: " + TokenMinutesVariable + " must be greater than zero");

        return ValidateOptionsResult.Success;
    }
}
