using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DanmaobTms.Api.Identity;

public static class AccessTokenValidation
{
    public const string InactiveSessionMessage = "The session is no longer active.";

    public static void Apply(JwtBearerOptions options, SessionTokenOptions sessionTokens)
    {
        TokenValidationParameters parameters = new TokenValidationParameters();
        parameters.ValidIssuer = sessionTokens.Issuer;
        parameters.ValidAudience = sessionTokens.Audience;
        parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(sessionTokens.SigningKey));
        parameters.ValidAlgorithms = new List<string> { SecurityAlgorithms.HmacSha256 };
        parameters.ClockSkew = TimeSpan.Zero;
        JwtBearerEvents events = new JwtBearerEvents();
        events.OnTokenValidated = ValidateSessionAsync;
        options.MapInboundClaims = false;
        options.TokenValidationParameters = parameters;
        options.Events = events;
    }

    public static async Task ValidateSessionAsync(TokenValidatedContext context)
    {
        ClaimsPrincipal? principal = context.Principal;
        if (principal is null)
        {
            context.Fail(InactiveSessionMessage);
            return;
        }
        string? userIdValue = principal.FindFirst(ClaimsCurrentUser.UserIdClaimType)?.Value;
        string? tenantIdValue = principal.FindFirst(ClaimsCurrentTenant.TenantIdClaimType)?.Value;
        if (Guid.TryParse(userIdValue, out Guid userId) == false)
        {
            context.Fail(InactiveSessionMessage);
            return;
        }
        if (Guid.TryParse(tenantIdValue, out Guid tenantId) == false)
        {
            context.Fail(InactiveSessionMessage);
            return;
        }
        ISessionStatus sessionStatus = context.HttpContext.RequestServices.GetRequiredService<ISessionStatus>();
        bool sessionActive = await sessionStatus.IsSessionActiveAsync(userId, tenantId, context.HttpContext.RequestAborted);
        if (sessionActive == false)
        {
            context.Fail(InactiveSessionMessage);
        }
    }
}
