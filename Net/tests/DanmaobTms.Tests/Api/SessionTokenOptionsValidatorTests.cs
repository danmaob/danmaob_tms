using DanmaobTms.Api.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class SessionTokenOptionsValidatorTests
{
    private const string SigningKey = "0123456789abcdef0123456789abcdef";

    private static SessionTokenOptions CreateValidOptions()
    {
        SessionTokenOptions options = new SessionTokenOptions();
        options.SigningKey = SigningKey;
        options.Issuer = "danmaob-tms";
        options.Audience = "danmaob-tms-web";
        options.AccessTokenMinutes = 15;
        options.RefreshTokenDays = 7;
        options.MaxFailedLoginAttempts = 5;
        options.LockoutMinutes = 15;
        return options;
    }

    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingSigningKey_FailsNamingTheVariable(string signingKey)
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.SigningKey = signingKey;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Missing required configuration: Auth__SigningKey", result.FailureMessage);
    }

    [Fact]
    public void Validate_SigningKeyOf31Bytes_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.SigningKey = new string('k', 31);
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: Auth__SigningKey must have at least 32 bytes", result.FailureMessage);
    }

    [Fact]
    public void Validate_SigningKeyOf32Bytes_Succeeds()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.SigningKey = new string('k', 32);
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_MissingIssuer_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.Issuer = string.Empty;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Missing required configuration: Auth__Issuer", result.FailureMessage);
    }

    [Fact]
    public void Validate_MissingAudience_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.Audience = string.Empty;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Missing required configuration: Auth__Audience", result.FailureMessage);
    }

    [Fact]
    public void Validate_ZeroAccessTokenMinutes_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.AccessTokenMinutes = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: Auth__AccessTokenMinutes must be greater than zero", result.FailureMessage);
    }

    [Fact]
    public void Validate_ZeroRefreshTokenDays_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.RefreshTokenDays = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: Auth__RefreshTokenDays must be greater than zero", result.FailureMessage);
    }

    [Fact]
    public void Validate_ZeroMaxFailedLoginAttempts_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.MaxFailedLoginAttempts = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: Auth__MaxFailedLoginAttempts must be greater than zero", result.FailureMessage);
    }

    [Fact]
    public void Validate_NegativeLockoutMinutes_FailsNamingTheVariable()
    {
        SessionTokenOptionsValidator validator = new SessionTokenOptionsValidator();
        SessionTokenOptions options = CreateValidOptions();
        options.LockoutMinutes = -1;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: Auth__LockoutMinutes must be greater than zero", result.FailureMessage);
    }
}
