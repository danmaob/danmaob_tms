using System;
using DanmaobTms.Api.Routing;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Identity;

public static class RefreshTokenCookie
{
    public const string Name = "tms_refresh";
    public const string Path = "/" + ApiRoutes.V1 + "/auth";

    public static void Append(HttpResponse response, string value, DateTimeOffset expiresAt)
    {
        CookieOptions options = CreateOptions();
        options.Expires = expiresAt;
        response.Cookies.Append(Name, value, options);
    }

    public static void Delete(HttpResponse response)
    {
        CookieOptions options = CreateOptions();
        response.Cookies.Delete(Name, options);
    }

    public static string? Read(HttpRequest request)
    {
        string? value = request.Cookies[Name];
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return value;
    }

    private static CookieOptions CreateOptions()
    {
        CookieOptions options = new CookieOptions();
        options.HttpOnly = true;
        options.Secure = true;
        options.SameSite = SameSiteMode.Strict;
        options.Path = Path;
        return options;
    }
}
