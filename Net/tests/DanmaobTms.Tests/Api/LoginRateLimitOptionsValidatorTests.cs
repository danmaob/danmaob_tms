using DanmaobTms.Api.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class LoginRateLimitOptionsValidatorTests
{
    private static LoginRateLimitOptions CreateValidOptions()
    {
        LoginRateLimitOptions options = new LoginRateLimitOptions();
        options.PermitLimit = 10;
        options.WindowSeconds = 60;
        return options;
    }

    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        LoginRateLimitOptionsValidator validator = new LoginRateLimitOptionsValidator();
        LoginRateLimitOptions options = CreateValidOptions();
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_ZeroPermitLimit_FailsNamingTheVariable()
    {
        LoginRateLimitOptionsValidator validator = new LoginRateLimitOptionsValidator();
        LoginRateLimitOptions options = CreateValidOptions();
        options.PermitLimit = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: LoginRateLimit__PermitLimit must be greater than zero", result.FailureMessage);
    }

    [Fact]
    public void Validate_ZeroWindowSeconds_FailsNamingTheVariable()
    {
        LoginRateLimitOptionsValidator validator = new LoginRateLimitOptionsValidator();
        LoginRateLimitOptions options = CreateValidOptions();
        options.WindowSeconds = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: LoginRateLimit__WindowSeconds must be greater than zero", result.FailureMessage);
    }

    [Fact]
    public void Validate_NegativeWindowSeconds_FailsNamingTheVariable()
    {
        LoginRateLimitOptionsValidator validator = new LoginRateLimitOptionsValidator();
        LoginRateLimitOptions options = CreateValidOptions();
        options.WindowSeconds = -1;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: LoginRateLimit__WindowSeconds must be greater than zero", result.FailureMessage);
    }
}
