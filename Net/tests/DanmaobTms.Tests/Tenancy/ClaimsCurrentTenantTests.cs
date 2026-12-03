using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Xunit;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Tenancy;

namespace DanmaobTms.Tests.Tenancy;

public sealed class ClaimsCurrentTenantTests
{
    private static readonly Guid TenantA = Guid.Parse("4f1c2d3e-5a6b-4c7d-8e9f-0a1b2c3d4e5f");
    private static readonly Guid TenantB = Guid.Parse("b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e");

    [Fact]
    public void TenantId_AuthenticatedUserWithOneTenantClaim_ReturnsTenantId()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("tenant_id", TenantA.ToString()));
        ClaimsCurrentTenant currentTenant = CreateCurrentTenant(user);

        Assert.Equal(TenantA, currentTenant.TenantId);
    }

    [Fact]
    public void TenantId_WithoutHttpContext_ThrowsTenantNotResolvedException()
    {
        HttpContextAccessor httpContextAccessor = new();
        ClaimsCurrentTenant currentTenant = new(httpContextAccessor);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => currentTenant.TenantId);

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    [Fact]
    public void TenantId_UnauthenticatedUser_ThrowsTenantNotResolvedException()
    {
        ClaimsPrincipal user = CreateUser(null, new Claim("tenant_id", TenantA.ToString()));
        ClaimsCurrentTenant currentTenant = CreateCurrentTenant(user);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => currentTenant.TenantId);

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    [Fact]
    public void TenantId_WithoutTenantClaim_ThrowsTenantNotResolvedException()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("user_id", "7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d"));
        ClaimsCurrentTenant currentTenant = CreateCurrentTenant(user);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => currentTenant.TenantId);

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("")]
    public void TenantId_InvalidTenantClaim_ThrowsTenantNotResolvedException(string claimValue)
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("tenant_id", claimValue));
        ClaimsCurrentTenant currentTenant = CreateCurrentTenant(user);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => currentTenant.TenantId);

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    [Fact]
    public void TenantId_TwoTenantClaims_ThrowsTenantNotResolvedException()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("tenant_id", TenantA.ToString()), new Claim("tenant_id", TenantB.ToString()));
        ClaimsCurrentTenant currentTenant = CreateCurrentTenant(user);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => currentTenant.TenantId);

        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    private static ClaimsPrincipal CreateUser(string? authenticationType, params Claim[] claims)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType));
    }

    private static ClaimsCurrentTenant CreateCurrentTenant(ClaimsPrincipal user)
    {
        DefaultHttpContext httpContext = new()
        {
            User = user
        };
        HttpContextAccessor httpContextAccessor = new()
        {
            HttpContext = httpContext
        };
        return new ClaimsCurrentTenant(httpContextAccessor);
    }
}
