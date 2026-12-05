using System;
using System.Net;
using System.Threading.RateLimiting;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Identity;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class LoginRateLimitTests
{
    [Fact]
    public void PartitionKey_WithoutRemoteAddress_IsUnknown()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        string key = LoginRateLimit.PartitionKey(context);
        Assert.Equal("unknown", key);
    }

    [Fact]
    public void PartitionKey_WithRemoteAddress_IsTheAddress()
    {
        DefaultHttpContext context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse("10.0.0.5");
        string key = LoginRateLimit.PartitionKey(context);
        Assert.Equal("10.0.0.5", key);
    }

    [Fact]
    public void CreateLimiterOptions_UsesTheConfiguredLimitWithoutQueue()
    {
        LoginRateLimitOptions loginRateLimit = new LoginRateLimitOptions();
        loginRateLimit.PermitLimit = 10;
        loginRateLimit.WindowSeconds = 60;
        FixedWindowRateLimiterOptions options = LoginRateLimit.CreateLimiterOptions(loginRateLimit);
        Assert.Equal(10, options.PermitLimit);
        Assert.Equal(TimeSpan.FromSeconds(60), options.Window);
        Assert.Equal(0, options.QueueLimit);
    }
}
