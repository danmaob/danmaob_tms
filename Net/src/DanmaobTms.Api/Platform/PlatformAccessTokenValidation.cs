using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DanmaobTms.Api.Platform;

public static class PlatformAccessTokenValidation
{
    public const string InactiveSessionMessage = "The platform session is no longer active.";

    public static void Apply(JwtBearerOptions options, SessionTokenOptions sessionTokens, PlatformTokenOptions platformTokens)
    {
        TokenValidationParameters parameters = new TokenValidationParameters();
        parameters.ValidIssuer = sessionTokens.Issuer;
        parameters.ValidAudience = platformTokens.Audience;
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
        string? platformAdminIdValue = principal?.FindFirst(ClaimsCurrentUser.UserIdClaimType)?.Value;
        bool hasAdmin = Guid.TryParse(platformAdminIdValue, out Guid platformAdminId);
        IPlatformSessionStatus sessionStatus = context.HttpContext.RequestServices.GetRequiredService<IPlatformSessionStatus>();
        bool sessionActive = hasAdmin && await sessionStatus.IsActiveAsync(platformAdminId, context.HttpContext.RequestAborted);
        if (sessionActive == false)
        {
            context.Fail(InactiveSessionMessage);
        }
    }
}
