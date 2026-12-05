using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Identity;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthLoginTests
{
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTheAccessTokenAndSetsTheRefreshCookie()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.Succeeded, new SessionTokens("access-1", new DateTimeOffset(2026, 12, 4, 18, 15, 0, TimeSpan.Zero), "refresh-1", new DateTimeOffset(2026, 12, 11, 18, 0, 0, TimeSpan.Zero))));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "correct-password"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        string setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("access-1", root.GetProperty("accessToken").GetString());
        Assert.Equal(new DateTimeOffset(2026, 12, 4, 18, 15, 0, TimeSpan.Zero), root.GetProperty("accessTokenExpiresAt").GetDateTimeOffset());
        Assert.StartsWith("tms_refresh=refresh-1;", setCookie);
        Assert.Contains("httponly", setCookie);
        Assert.Equal("ana@example.com", passwordSignIn.Email);
        Assert.Equal("correct-password", passwordSignIn.Password);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsInvalidCredentialsWithoutCookie()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "wrong-password"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("invalid_credentials", root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("title").GetString()));
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Login_WithSeveralCompanies_ReturnsCompanySelectionRequired()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.CompanySelectionRequired, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "correct-password"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("company_selection_required", root.GetProperty("code").GetString());
        Assert.Equal(409, root.GetProperty("status").GetInt32());
        Assert.False(response.Headers.Contains("Set-Cookie"));
    }

    [Fact]
    public async Task Login_WithEmptyBody_SignsInWithEmptyCredentials()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using StringContent content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await client.PostAsync("/api/v1/auth/login", content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(string.Empty, passwordSignIn.Email);
        Assert.Equal(string.Empty, passwordSignIn.Password);
    }

    [Fact]
    public async Task Login_OverTheLimit_ReturnsTooManyRequests()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus).WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["LoginRateLimit:PermitLimit"] = "2" })));
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpResponseMessage first = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "wrong-password"));
        using HttpResponseMessage second = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "wrong-password"));
        using HttpResponseMessage third = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("ana@example.com", "wrong-password"));
        string body = await third.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("too_many_requests", root.GetProperty("code").GetString());
        Assert.Equal(2, passwordSignIn.CallCount);
    }
}
