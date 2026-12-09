using DanmaobTms.Api.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformTokenOptionsValidatorTests
{
    private static PlatformTokenOptions CreateValidOptions()
    {
        PlatformTokenOptions options = new PlatformTokenOptions();
        options.Audience = "danmaob-tms-platform";
        options.AccessTokenMinutes = 30;
        return options;
    }

    private static PlatformTokenOptionsValidator CreateValidator()
    {
        SessionTokenOptions sessionTokens = new SessionTokenOptions();
        sessionTokens.Audience = "danmaob-tms-web";
        return new PlatformTokenOptionsValidator(Options.Create(sessionTokens));
    }

    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        PlatformTokenOptionsValidator validator = CreateValidator();
        PlatformTokenOptions options = CreateValidOptions();
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingAudience_FailsNamingTheVariable(string audience)
    {
        PlatformTokenOptionsValidator validator = CreateValidator();
        PlatformTokenOptions options = CreateValidOptions();
        options.Audience = audience;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Missing required configuration: PlatformAuth__Audience", result.FailureMessage);
    }

    [Fact]
    public void Validate_SameAudienceAsTheCompanies_FailsNamingBothVariables()
    {
        PlatformTokenOptionsValidator validator = CreateValidator();
        PlatformTokenOptions options = CreateValidOptions();
        options.Audience = "danmaob-tms-web";
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: PlatformAuth__Audience must differ from Auth__Audience", result.FailureMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_NonPositiveMinutes_FailsNamingTheVariable(int accessTokenMinutes)
    {
        PlatformTokenOptionsValidator validator = CreateValidator();
        PlatformTokenOptions options = CreateValidOptions();
        options.AccessTokenMinutes = accessTokenMinutes;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: PlatformAuth__AccessTokenMinutes must be greater than zero", result.FailureMessage);
    }
}
