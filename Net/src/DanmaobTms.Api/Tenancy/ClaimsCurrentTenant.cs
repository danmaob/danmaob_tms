using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using DanmaobTms.Application.Tenancy;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Tenancy;

public sealed class ClaimsCurrentTenant : ICurrentTenant
{
    public const string TenantIdClaimType = "tenant_id";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClaimsCurrentTenant(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId => ResolveTenantId();

    private Guid ResolveTenantId()
    {
        HttpContext? httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            throw new TenantNotResolvedException();
        }

        ClaimsPrincipal user = httpContext.User;
        IIdentity? identity = user.Identity;
        if (identity is null || identity.IsAuthenticated is false)
        {
            throw new TenantNotResolvedException();
        }

        List<Claim> tenantClaims = user.FindAll(TenantIdClaimType).ToList();
        if (tenantClaims.Count is not 1)
        {
            throw new TenantNotResolvedException();
        }

        bool parseFailed = !Guid.TryParse(tenantClaims[0].Value, out Guid tenantId);
        if (parseFailed)
        {
            throw new TenantNotResolvedException();
        }

        if (tenantId == Guid.Empty)
        {
            throw new TenantNotResolvedException();
        }

        return tenantId;
    }
}
