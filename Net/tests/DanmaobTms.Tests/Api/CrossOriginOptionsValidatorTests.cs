using DanmaobTms.Api.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CrossOriginOptionsValidatorTests
{
    [Fact]
    public void Validate_NoOrigins_Succeeds()
    {
        CrossOriginOptionsValidator validator = new CrossOriginOptionsValidator();

        ValidateOptionsResult result = validator.Validate(null, new CrossOriginOptions());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_HttpsAndHttpOrigins_Succeeds()
    {
        CrossOriginOptionsValidator validator = new CrossOriginOptionsValidator();
        CrossOriginOptions options = new CrossOriginOptions { AllowedOrigins = new string[] { "https://app.example.com", "http://localhost:5173" } };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_Wildcard_FailsNamingTheVariable()
    {
        CrossOriginOptionsValidator validator = new CrossOriginOptionsValidator();
        CrossOriginOptions options = new CrossOriginOptions { AllowedOrigins = new string[] { "https://app.example.com", "*" } };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("Cors__AllowedOrigins__1", result.FailureMessage);
    }

    [Fact]
    public void Validate_OriginWithPath_FailsNamingTheVariable()
    {
        CrossOriginOptionsValidator validator = new CrossOriginOptionsValidator();
        CrossOriginOptions options = new CrossOriginOptions { AllowedOrigins = new string[] { "https://app.example.com/" } };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("Cors__AllowedOrigins__0", result.FailureMessage);
    }
}
