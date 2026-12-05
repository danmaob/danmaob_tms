using System;
using System.Net;
using System.Threading.RateLimiting;
using DanmaobTms.Api.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;

namespace DanmaobTms.Api.Identity;

public static class LoginRateLimit
{
    public const string PolicyName = "login";
    public const string UnknownClient = "unknown";

    public static void Apply(RateLimiterOptions options, LoginRateLimitOptions loginRateLimit)
    {
        options.AddPolicy<string>(PolicyName, httpContext => RateLimitPartition.GetFixedWindowLimiter(PartitionKey(httpContext), key => CreateLimiterOptions(loginRateLimit)));
    }

    public static string PartitionKey(HttpContext httpContext)
    {
        IPAddress? address = httpContext.Connection.RemoteIpAddress;
        if (address is null)
        {
            return UnknownClient;
        }
        return address.ToString();
    }

    public static FixedWindowRateLimiterOptions CreateLimiterOptions(LoginRateLimitOptions loginRateLimit)
    {
        FixedWindowRateLimiterOptions options = new FixedWindowRateLimiterOptions();
        options.PermitLimit = loginRateLimit.PermitLimit;
        options.Window = TimeSpan.FromSeconds(loginRateLimit.WindowSeconds);
        options.QueueLimit = 0;
        return options;
    }
}
