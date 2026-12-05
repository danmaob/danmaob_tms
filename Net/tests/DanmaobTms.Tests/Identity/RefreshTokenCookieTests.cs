using System;
using DanmaobTms.Api.Identity;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class RefreshTokenCookieTests
{
    [Fact]
    public void Path_IsTheAuthRoute()
    {
        Assert.Equal("/api/v1/auth", RefreshTokenCookie.Path);
    }

    [Fact]
    public void Append_WritesAnHttpOnlySecureStrictCookieForTheAuthPath()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        RefreshTokenCookie.Append(context.Response, "refresh-1", new DateTimeOffset(2026, 12, 11, 18, 0, 0, TimeSpan.Zero));
        string header = context.Response.Headers.SetCookie.ToString();
        Assert.StartsWith("tms_refresh=refresh-1;", header);
        Assert.Contains("expires=Fri, 11 Dec 2026 18:00:00 GMT", header);
        Assert.Contains("path=/api/v1/auth", header);
        Assert.Contains("secure", header);
        Assert.Contains("samesite=strict", header);
        Assert.Contains("httponly", header);
    }

    [Fact]
    public void Delete_WritesAnExpiredEmptyCookieForTheAuthPath()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        RefreshTokenCookie.Delete(context.Response);
        string header = context.Response.Headers.SetCookie.ToString();
        Assert.StartsWith("tms_refresh=;", header);
        Assert.Contains("expires=Thu, 01 Jan 1970 00:00:00 GMT", header);
        Assert.Contains("path=/api/v1/auth", header);
        Assert.Contains("httponly", header);
    }

    [Fact]
    public void Read_WithTheCookie_ReturnsItsValue()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers.Cookie = "tms_refresh=refresh-1";
        string? value = RefreshTokenCookie.Read(context.Request);
        Assert.Equal("refresh-1", value);
    }

    [Fact]
    public void Read_WithoutTheCookie_ReturnsNull()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        string? value = RefreshTokenCookie.Read(context.Request);
        Assert.Null(value);
    }

    [Fact]
    public void Read_WithAnEmptyCookie_ReturnsNull()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        context.Request.Headers.Cookie = "tms_refresh=";
        string? value = RefreshTokenCookie.Read(context.Request);
        Assert.Null(value);
    }
}
