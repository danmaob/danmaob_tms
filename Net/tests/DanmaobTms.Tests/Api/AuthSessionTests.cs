using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthSessionTests
{
    [Fact]
    public async Task Session_WithAValidAccessToken_ReturnsTheUserAndTheCompany()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        IAccessTokenIssuer issuer = factory.Services.GetRequiredService<IAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("11111111-1111-1111-1111-111111111111"), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("33333333-3333-3333-3333-333333333333"));
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/session");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", issued.Token);
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(new Guid("11111111-1111-1111-1111-111111111111"), root.GetProperty("userId").GetGuid());
        Assert.Equal(new Guid("33333333-3333-3333-3333-333333333333"), root.GetProperty("tenantId").GetGuid());
    }

    [Fact]
    public async Task Session_WithoutAccessToken_ReturnsUnauthorized()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpResponseMessage response = await client.GetAsync("/api/v1/auth/session");
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Session_WhenTheSessionIsNoLongerActive_ReturnsUnauthorized()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(false);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        IAccessTokenIssuer issuer = factory.Services.GetRequiredService<IAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(new Guid("11111111-1111-1111-1111-111111111111"), new Guid("22222222-2222-2222-2222-222222222222"), new Guid("33333333-3333-3333-3333-333333333333"));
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
