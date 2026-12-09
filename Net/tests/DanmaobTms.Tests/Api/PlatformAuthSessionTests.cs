using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAuthSessionTests
{
    [Fact]
    public async Task Session_WithAPlatformToken_ReturnsTheAdministrator()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        IPlatformAccessTokenIssuer issuer = factory.Services.GetRequiredService<IPlatformAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("44444444-4444-4444-4444-444444444444"));
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/auth/session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", issued.Token);
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new Guid("44444444-4444-4444-4444-444444444444"), root.GetProperty("platformAdminId").GetGuid());
    }

    [Fact]
    public async Task Session_WithoutToken_ReturnsUnauthorized()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.GetAsync("/api/v1/platform/auth/session");
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Session_WhenTheAdministratorIsNoLongerActive_ReturnsUnauthorized()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(false);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        IPlatformAccessTokenIssuer issuer = factory.Services.GetRequiredService<IPlatformAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("44444444-4444-4444-4444-444444444444"));
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/auth/session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", issued.Token);
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }
}
