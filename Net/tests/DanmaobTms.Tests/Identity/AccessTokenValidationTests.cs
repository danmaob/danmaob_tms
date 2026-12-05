using System;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class AccessTokenValidationTests
{
    private const string SigningKey = "danmaob-tms-test-signing-key-0123456789";

    private static SessionTokenOptions CreateSessionTokens()
    {
        SessionTokenOptions sessionTokens = new SessionTokenOptions();
        sessionTokens.SigningKey = SigningKey;
        sessionTokens.Issuer = "danmaob-tms";
        sessionTokens.Audience = "danmaob-tms-web";
        return sessionTokens;
    }

    [Fact]
    public void Apply_ValidatesIssuerAudienceAlgorithmAndExactLifetime()
    {
        JwtBearerOptions options = new JwtBearerOptions();
        AccessTokenValidation.Apply(options, CreateSessionTokens());
        TokenValidationParameters parameters = options.TokenValidationParameters;
        Assert.Equal("danmaob-tms", parameters.ValidIssuer);
        Assert.Equal("danmaob-tms-web", parameters.ValidAudience);
        Assert.Equal(new string[] { SecurityAlgorithms.HmacSha256 }, parameters.ValidAlgorithms);
        Assert.Equal(TimeSpan.Zero, parameters.ClockSkew);
    }

    [Fact]
    public void Apply_UsesTheConfiguredSigningKey()
    {
        JwtBearerOptions options = new JwtBearerOptions();
        AccessTokenValidation.Apply(options, CreateSessionTokens());
        SymmetricSecurityKey? key = options.TokenValidationParameters.IssuerSigningKey as SymmetricSecurityKey;
        Assert.NotNull(key);
        Assert.Equal(Encoding.UTF8.GetBytes(SigningKey), key.Key);
    }

    [Fact]
    public void Apply_KeepsTheClaimNamesOfTheToken()
    {
        JwtBearerOptions options = new JwtBearerOptions();
        AccessTokenValidation.Apply(options, CreateSessionTokens());
        Assert.False(options.MapInboundClaims);
    }

    [Fact]
    public void Apply_ChecksTheSessionAfterTheTokenIsValidated()
    {
        JwtBearerOptions options = new JwtBearerOptions();
        AccessTokenValidation.Apply(options, CreateSessionTokens());
        Func<TokenValidatedContext, Task> expected = AccessTokenValidation.ValidateSessionAsync;
        Assert.Equal(expected, options.Events.OnTokenValidated);
    }
}
