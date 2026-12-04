using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Identity;

public sealed class ClaimsCurrentUser : ICurrentUser
{
    public const string UserIdClaimType = "sub";

    public const string InvalidUserClaimMessage = "The authenticated request has no valid user id claim.";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClaimsCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId => ResolveUserId();

    private Guid? ResolveUserId()
    {
        HttpContext? httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return null;
        }

        ClaimsPrincipal user = httpContext.User;
        IIdentity? identity = user.Identity;
        if (identity is null || identity.IsAuthenticated is false)
        {
            return null;
        }

        List<Claim> userClaims = user.FindAll(UserIdClaimType).ToList();
        if (userClaims.Count != 1)
        {
            throw new InvalidOperationException(InvalidUserClaimMessage);
        }

        if (!Guid.TryParse(userClaims[0].Value, out Guid userId))
        {
            throw new InvalidOperationException(InvalidUserClaimMessage);
        }

        if (userId == Guid.Empty)
        {
            throw new InvalidOperationException(InvalidUserClaimMessage);
        }

        return userId;
    }
}
