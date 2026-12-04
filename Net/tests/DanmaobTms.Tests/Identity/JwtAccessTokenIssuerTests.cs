using System;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class JwtAccessTokenIssuerTests
{
    private const string SigningKey = "0123456789abcdef0123456789abcdef";
    private static readonly Guid UserA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");
    private static readonly Guid AccountA = Guid.Parse("9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f");
    private static readonly Guid TenantA = Guid.Parse("0d1e2f3a-4b5c-4d6e-9f7a-8b9c0d1e2f3a");
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    private static JwtAccessTokenIssuer CreateIssuer()
    {
        SessionTokenOptions options = new SessionTokenOptions();
        options.SigningKey = SigningKey;
        options.Issuer = "danmaob-tms";
        options.Audience = "danmaob-tms-web";
        options.AccessTokenMinutes = 15;
        options.RefreshTokenDays = 7;
        options.MaxFailedLoginAttempts = 5;
        options.LockoutMinutes = 15;
        return new JwtAccessTokenIssuer(Options.Create(options), new FixedTimeProvider(Now));
    }

    private static TokenValidationParameters CreateValidationParameters(string signingKey)
    {
        TokenValidationParameters parameters = new TokenValidationParameters();
        parameters.ValidIssuer = "danmaob-tms";
        parameters.ValidAudience = "danmaob-tms-web";
        parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        parameters.ValidateLifetime = false;
        return parameters;
    }

    [Fact]
    public void Issue_ReturnsExpirationAfterTheConfiguredMinutes()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        Assert.Equal(Now.AddMinutes(15), issued.ExpiresAt);
    }

    [Fact]
    public void Issue_TokenCarriesUserAccountAndCompany()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        JsonWebToken token = new JsonWebToken(issued.Token);
        Assert.Equal(UserA.ToString(), token.GetClaim("sub").Value);
        Assert.Equal(AccountA.ToString(), token.GetClaim("account_id").Value);
        Assert.Equal(TenantA.ToString(), token.GetClaim("tenant_id").Value);
    }

    [Fact]
    public void Issue_TokenCarriesIssuerAudienceAndTimes()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        JsonWebToken token = new JsonWebToken(issued.Token);
        Assert.Equal("danmaob-tms", token.Issuer);
        Assert.Equal("danmaob-tms-web", Assert.Single(token.Audiences));
        Assert.Equal(Now.UtcDateTime, token.IssuedAt);
        Assert.Equal(Now.UtcDateTime, token.ValidFrom);
        Assert.Equal(Now.AddMinutes(15).UtcDateTime, token.ValidTo);
    }

    [Fact]
    public void Issue_TokenIsSignedWithHmacSha256()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        JsonWebToken token = new JsonWebToken(issued.Token);
        Assert.Equal(SecurityAlgorithms.HmacSha256, token.Alg);
    }

    [Fact]
    public async Task Issue_TokenValidatesWithTheSigningKey()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        TokenValidationResult result = await handler.ValidateTokenAsync(issued.Token, CreateValidationParameters(SigningKey));
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Issue_TokenDoesNotValidateWithAnotherKey()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        IssuedAccessToken issued = issuer.Issue(UserA, AccountA, TenantA);
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        TokenValidationResult result = await handler.ValidateTokenAsync(issued.Token, CreateValidationParameters(new string('x', 32)));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Issue_EmptyUserId_ThrowsArgumentException()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => issuer.Issue(Guid.Empty, AccountA, TenantA));
        Assert.Equal("userId", exception.ParamName);
        Assert.StartsWith("An access token requires a user.", exception.Message);
    }

    [Fact]
    public void Issue_EmptyCustomerAccountId_ThrowsArgumentException()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => issuer.Issue(UserA, Guid.Empty, TenantA));
        Assert.Equal("customerAccountId", exception.ParamName);
        Assert.StartsWith("An access token requires a customer account.", exception.Message);
    }

    [Fact]
    public void Issue_EmptyTenantId_ThrowsArgumentException()
    {
        JwtAccessTokenIssuer issuer = CreateIssuer();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => issuer.Issue(UserA, AccountA, Guid.Empty));
        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("An access token requires a company.", exception.Message);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _utcNow;
        }
    }
}
