using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthRefreshTests
{
    [Fact]
    public async Task Refresh_WithAValidCookie_ReturnsNewTokensAndRotatesTheCookie()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(new SessionTokens("access-2", new DateTimeOffset(2026, 12, 4, 18, 30, 0, TimeSpan.Zero), "refresh-2", new DateTimeOffset(2026, 12, 11, 18, 0, 0, TimeSpan.Zero)));
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        request.Headers.Add("Cookie", "tms_refresh=refresh-1");
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        string setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("access-2", root.GetProperty("accessToken").GetString());
        Assert.Equal(new DateTimeOffset(2026, 12, 4, 18, 30, 0, TimeSpan.Zero), root.GetProperty("accessTokenExpiresAt").GetDateTimeOffset());
        Assert.StartsWith("tms_refresh=refresh-2;", setCookie);
        Assert.Equal("refresh-1", sessionRenewal.RefreshedToken);
    }

    [Fact]
    public async Task Refresh_WithoutCookie_ReturnsUnauthorized()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
        Assert.Null(sessionRenewal.RefreshedToken);
    }

    [Fact]
    public async Task Refresh_WithARejectedToken_ReturnsUnauthorizedAndDeletesTheCookie()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        request.Headers.Add("Cookie", "tms_refresh=refresh-1");
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        string setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
        Assert.StartsWith("tms_refresh=;", setCookie);
        Assert.Equal("refresh-1", sessionRenewal.RefreshedToken);
    }
}
