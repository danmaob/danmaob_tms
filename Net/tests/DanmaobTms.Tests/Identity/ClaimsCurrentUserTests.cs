using System;
using System.Security.Claims;
using DanmaobTms.Api.Identity;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class ClaimsCurrentUserTests
{
    private static readonly Guid UserA = Guid.Parse("5e6f7a8b-9c0d-4e1f-8a2b-4c5d6e7f8a9b");

    private static readonly Guid UserB = Guid.Parse("6f7a8b9c-0d1e-4f2a-9b3c-5d6e7f8a9b0c");

    private static ClaimsPrincipal CreateUser(string? authenticationType, params Claim[] claims) =>
        new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType));

    private static ClaimsCurrentUser CreateCurrentUser(ClaimsPrincipal user)
    {
        DefaultHttpContext httpContext = new();
        httpContext.User = user;
        HttpContextAccessor httpContextAccessor = new() { HttpContext = httpContext };
        return new ClaimsCurrentUser(httpContextAccessor);
    }

    [Fact]
    public void UserId_AuthenticatedUserWithOneSubClaim_ReturnsUserId()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("sub", UserA.ToString()));
        ClaimsCurrentUser currentUser = CreateCurrentUser(user);
        Guid? userId = currentUser.UserId;
        Assert.Equal(UserA, userId);
    }

    [Fact]
    public void UserId_WithoutHttpContext_ReturnsNull()
    {
        HttpContextAccessor httpContextAccessor = new HttpContextAccessor();
        ClaimsCurrentUser currentUser = new ClaimsCurrentUser(httpContextAccessor);
        Assert.Null(currentUser.UserId);
    }

    [Fact]
    public void UserId_UnauthenticatedUser_ReturnsNull()
    {
        ClaimsPrincipal user = CreateUser(null, new Claim("sub", UserA.ToString()));
        ClaimsCurrentUser currentUser = CreateCurrentUser(user);
        Assert.Null(currentUser.UserId);
    }

    [Fact]
    public void UserId_AuthenticatedWithoutSubClaim_ThrowsInvalidOperationException()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("tenant_id", "4f1c2d3e-5a6b-4c7d-8e9f-0a1b2c3d4e5f"));
        ClaimsCurrentUser currentUser = CreateCurrentUser(user);
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => currentUser.UserId);
        Assert.Equal("The authenticated request has no valid user id claim.", exception.Message);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("")]
    public void UserId_AuthenticatedInvalidSubClaim_ThrowsInvalidOperationException(string claimValue)
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("sub", claimValue));
        ClaimsCurrentUser currentUser = CreateCurrentUser(user);
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => currentUser.UserId);
        Assert.Equal("The authenticated request has no valid user id claim.", exception.Message);
    }

    [Fact]
    public void UserId_AuthenticatedTwoSubClaims_ThrowsInvalidOperationException()
    {
        ClaimsPrincipal user = CreateUser("Test", new Claim("sub", UserA.ToString()), new Claim("sub", UserB.ToString()));
        ClaimsCurrentUser currentUser = CreateCurrentUser(user);
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => currentUser.UserId);
        Assert.Equal("The authenticated request has no valid user id claim.", exception.Message);
    }
}
