using System;
using System.Collections.Generic;
using System.Text;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DanmaobTms.Api.Platform;

public sealed class JwtPlatformAccessTokenIssuer : IPlatformAccessTokenIssuer
{
    private readonly SessionTokenOptions _sessionTokens;
    private readonly PlatformTokenOptions _platformTokens;
    private readonly TimeProvider _timeProvider;

    public JwtPlatformAccessTokenIssuer(IOptions<SessionTokenOptions> sessionTokens, IOptions<PlatformTokenOptions> platformTokens, TimeProvider timeProvider)
    {
        _sessionTokens = sessionTokens.Value;
        _platformTokens = platformTokens.Value;
        _timeProvider = timeProvider;
    }

    public IssuedAccessToken Issue(Guid platformAdminId)
    {
        if (platformAdminId == Guid.Empty)
        {
            throw new ArgumentException("A platform access token requires an administrator.", nameof(platformAdminId));
        }

        DateTimeOffset issuedAt = _timeProvider.GetUtcNow();
        DateTimeOffset expiresAt = issuedAt.AddMinutes(_platformTokens.AccessTokenMinutes);
        SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_sessionTokens.SigningKey));
        Dictionary<string, object> claims = new Dictionary<string, object>();
        claims.Add(ClaimsCurrentUser.UserIdClaimType, platformAdminId.ToString());
        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
        descriptor.Issuer = _sessionTokens.Issuer;
        descriptor.Audience = _platformTokens.Audience;
        descriptor.IssuedAt = issuedAt.UtcDateTime;
        descriptor.NotBefore = issuedAt.UtcDateTime;
        descriptor.Expires = expiresAt.UtcDateTime;
        descriptor.Claims = claims;
        descriptor.SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        string token = handler.CreateToken(descriptor);
        return new IssuedAccessToken(token, expiresAt);
    }
}
