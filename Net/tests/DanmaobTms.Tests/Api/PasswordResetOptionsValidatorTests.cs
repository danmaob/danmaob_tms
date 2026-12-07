using DanmaobTms.Api.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PasswordResetOptionsValidatorTests
{
    private static PasswordResetOptions CreateValidOptions()
    {
        PasswordResetOptions options = new PasswordResetOptions();
        options.LinkBaseUrl = "https://app.example.com/restablecer";
        options.TokenMinutes = 30;
        return options;
    }

    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        PasswordResetOptionsValidator validator = new PasswordResetOptionsValidator();
        PasswordResetOptions options = CreateValidOptions();
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_EmptyLinkBaseUrl_FailsNamingTheVariable()
    {
        PasswordResetOptionsValidator validator = new PasswordResetOptionsValidator();
        PasswordResetOptions options = CreateValidOptions();
        options.LinkBaseUrl = string.Empty;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Missing required configuration: PasswordReset__LinkBaseUrl", result.FailureMessage);
    }

    [Theory]
    [InlineData("app.example.com/restablecer")]
    [InlineData("ftp://app.example.com/restablecer")]
    public void Validate_LinkBaseUrlNotHttp_FailsNamingTheVariable(string linkBaseUrl)
    {
        PasswordResetOptionsValidator validator = new PasswordResetOptionsValidator();
        PasswordResetOptions options = CreateValidOptions();
        options.LinkBaseUrl = linkBaseUrl;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: PasswordReset__LinkBaseUrl must be an absolute http or https address", result.FailureMessage);
    }

    [Fact]
    public void Validate_ZeroTokenMinutes_FailsNamingTheVariable()
    {
        PasswordResetOptionsValidator validator = new PasswordResetOptionsValidator();
        PasswordResetOptions options = CreateValidOptions();
        options.TokenMinutes = 0;
        ValidateOptionsResult result = validator.Validate(null, options);
        Assert.True(result.Failed);
        Assert.Equal("Invalid configuration: PasswordReset__TokenMinutes must be greater than zero", result.FailureMessage);
    }
}
