using System;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Api.Configuration;

public sealed class CrossOriginOptionsValidator : IValidateOptions<CrossOriginOptions>
{
    public const string AllowedOriginsVariable = "Cors__AllowedOrigins__";

    public ValidateOptionsResult Validate(string? name, CrossOriginOptions options)
    {
        for (int index = 0; index < options.AllowedOrigins.Length; index++)
        {
            if (!IsOrigin(options.AllowedOrigins[index]))
            {
                return ValidateOptionsResult.Fail("Invalid configuration: " + AllowedOriginsVariable + index + " must be an origin such as https://app.example.com");
            }
        }

        return ValidateOptionsResult.Success;
    }

    private static bool IsOrigin(string origin)
    {
        if (!Uri.TryCreate(origin, UriKind.Absolute, out Uri? uri))
        {
            return false;
        }

        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
        {
            return false;
        }

        return string.Equals(origin, uri.GetLeftPart(UriPartial.Authority), StringComparison.Ordinal);
    }
}
