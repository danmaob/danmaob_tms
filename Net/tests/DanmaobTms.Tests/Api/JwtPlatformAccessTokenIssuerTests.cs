using System;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Identity;
using DanmaobTms.Tests.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class JwtPlatformAccessTokenIssuerTests
{
    private const string SigningKey = "0123456789abcdef0123456789abcdef";
    private static readonly Guid AdminA = Guid.Parse("7e8f9a0b-1c2d-4e3f-8a4b-5c6d7e8f9a0b");
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    private static JwtPlatformAccessTokenIssuer CreateIssuer()
    {
        SessionTokenOptions sessionTokens = new SessionTokenOptions();
        sessionTokens.SigningKey = SigningKey;
        sessionTokens.Issuer = "danmaob-tms";
        sessionTokens.Audience = "danmaob-tms-web";
        PlatformTokenOptions platformTokens = new PlatformTokenOptions();
        platformTokens.Audience = "danmaob-tms-platform";
        platformTokens.AccessTokenMinutes = 30;
        return new JwtPlatformAccessTokenIssuer(Options.Create(sessionTokens), Options.Create(platformTokens), new StoppedClock(Now));
    }

    [Fact]
    public void Issue_ReturnsExpirationAfterThePlatformMinutes()
    {
        JwtPlatformAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(AdminA);
        Assert.Equal(Now.AddMinutes(30), issued.ExpiresAt);
    }

    [Fact]
    public void Issue_TokenCarriesOnlyTheAdministrator()
    {
        JwtPlatformAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(AdminA);
        JsonWebToken token = new JsonWebToken(issued.Token);
        Assert.Equal(AdminA.ToString(), token.GetClaim("sub").Value);
        Assert.DoesNotContain(token.Claims, claim => claim.Type == "tenant_id");
        Assert.DoesNotContain(token.Claims, claim => claim.Type == "account_id");
    }

    [Fact]
    public void Issue_TokenCarriesTheIssuerAndThePlatformAudience()
    {
        JwtPlatformAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(AdminA);
        JsonWebToken token = new JsonWebToken(issued.Token);
        Assert.Equal("danmaob-tms", token.Issuer);
        Assert.Equal("danmaob-tms-platform", Assert.Single(token.Audiences));
        Assert.Equal(Now.AddMinutes(30).UtcDateTime, token.ValidTo);
    }

    [Fact]
    public async Task Issue_TokenValidatesWithTheSigningKey()
    {
        JwtPlatformAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(AdminA);
        TokenValidationParameters parameters = new TokenValidationParameters();
        parameters.ValidIssuer = "danmaob-tms";
        parameters.ValidAudience = "danmaob-tms-platform";
        parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey));
        parameters.ValidateLifetime = false;
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        TokenValidationResult result = await handler.ValidateTokenAsync(issued.Token, parameters);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Issue_EmptyAdministrator_ThrowsArgumentException()
    {
        JwtPlatformAccessTokenIssuer issuer = CreateIssuer();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => issuer.Issue(Guid.Empty));
        Assert.Equal("platformAdminId", exception.ParamName);
        Assert.StartsWith("A platform access token requires an administrator.", exception.Message);
    }
}
