using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAuthLoginTests
{
    [Fact]
    public async Task Login_RightCredentials_ReturnsTheAccessTokenWithoutCookie()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.Succeeded, new IssuedAccessToken("platform-access-1", new DateTimeOffset(2026, 12, 8, 10, 30, 0, TimeSpan.Zero))));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/platform/auth/login", new LoginRequest("root@example.com", "correct horse battery staple"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("platform-access-1", root.GetProperty("accessToken").GetString());
        Assert.Equal(new DateTimeOffset(2026, 12, 8, 10, 30, 0, TimeSpan.Zero), root.GetProperty("accessTokenExpiresAt").GetDateTimeOffset());
        Assert.False(response.Headers.Contains("Set-Cookie"));
        Assert.Equal("root@example.com", platformSignIn.Email);
        Assert.Equal("correct horse battery staple", platformSignIn.Password);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsInvalidCredentials()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/platform/auth/login", new LoginRequest("root@example.com", "wrong horse battery staple"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("invalid_credentials", root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("title").GetString()));
    }
}
