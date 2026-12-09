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

public sealed class PlatformTokenSeparationTests
{
    [Fact]
    public async Task PlatformSession_WithACompanyToken_ReturnsUnauthorized()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        IAccessTokenIssuer issuer = factory.Services.GetRequiredService<IAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("11111111-1111-1111-1111-111111111111"), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("33333333-3333-3333-3333-333333333333"));
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/auth/session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", issued.Token);
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CompanySession_WithAPlatformToken_ReturnsUnauthorized()
    {
        FakePlatformSignIn platformSignIn = new FakePlatformSignIn(new PlatformSignInResult(PlatformSignInStatus.InvalidCredentials, null));
        FakePlatformSessionStatus platformSessionStatus = new FakePlatformSessionStatus(true);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformAuthFakes.CreateFactory(baseFactory, platformSignIn, platformSessionStatus, sessionStatus);
        using HttpClient client = factory.CreateClient();
        IPlatformAccessTokenIssuer issuer = factory.Services.GetRequiredService<IPlatformAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("44444444-4444-4444-4444-444444444444"));
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", issued.Token);
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }
}
