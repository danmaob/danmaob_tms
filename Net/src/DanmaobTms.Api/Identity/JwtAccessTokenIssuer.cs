using System;
using System.Collections.Generic;
using System.Text;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DanmaobTms.Api.Identity;

public sealed class JwtAccessTokenIssuer : IAccessTokenIssuer
{
    public const string CustomerAccountIdClaimType = "account_id";
    private readonly SessionTokenOptions _options;
    private readonly TimeProvider _timeProvider;

    public JwtAccessTokenIssuer(IOptions<SessionTokenOptions> options, TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public IssuedAccessToken Issue(Guid userId, Guid customerAccountId, Guid tenantId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("An access token requires a user.", nameof(userId));
        }
        if (customerAccountId == Guid.Empty)
        {
            throw new ArgumentException("An access token requires a customer account.", nameof(customerAccountId));
        }
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("An access token requires a company.", nameof(tenantId));
        }
        DateTimeOffset issuedAt = _timeProvider.GetUtcNow();
        DateTimeOffset expiresAt = issuedAt.AddMinutes(_options.AccessTokenMinutes);
        SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        Dictionary<string, object> claims = new Dictionary<string, object>();
        claims.Add(ClaimsCurrentUser.UserIdClaimType, userId.ToString());
        claims.Add(CustomerAccountIdClaimType, customerAccountId.ToString());
        claims.Add(ClaimsCurrentTenant.TenantIdClaimType, tenantId.ToString());
        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
        descriptor.Issuer = _options.Issuer;
        descriptor.Audience = _options.Audience;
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
