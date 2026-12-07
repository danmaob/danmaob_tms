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

public sealed class PasswordResetEndpointTests
{
    [Fact]
    public async Task Request_AnyEmail_ReturnsAcceptedWithoutBody()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/password-reset/request", new PasswordResetRequest("nadie@example.com"));
        string body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal(string.Empty, body);
        Assert.Equal("nadie@example.com", passwordReset.RequestedEmail);
    }

    [Fact]
    public async Task Request_EmptyBody_RequestsWithAnEmptyEmail()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset);
        using HttpClient client = factory.CreateClient();
        using StringContent content = new StringContent(string.Empty, Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await client.PostAsync("/api/v1/auth/password-reset/request", content);
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal(string.Empty, passwordReset.RequestedEmail);
    }

    [Fact]
    public async Task Confirm_Succeeded_ReturnsNoContent()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/password-reset/confirm", new PasswordResetConfirmation("token-1", "a brand new password 2026"));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("token-1", passwordReset.ConfirmedToken);
        Assert.Equal("a brand new password 2026", passwordReset.ConfirmedPassword);
    }

    [Fact]
    public async Task Confirm_InvalidToken_ReturnsInvalidResetToken()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.InvalidToken);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/password-reset/confirm", new PasswordResetConfirmation("token-1", "a brand new password 2026"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("invalid_reset_token", root.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task Confirm_InvalidPassword_ReturnsInvalidPassword()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.InvalidPassword);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset);
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/v1/auth/password-reset/confirm", new PasswordResetConfirmation("token-1", "short"));
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_password", root.GetProperty("code").GetString());
        Assert.Equal(400, root.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Request_OverTheLimit_ReturnsTooManyRequests()
    {
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PasswordResetFakes.CreateFactory(baseFactory, passwordReset).WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["LoginRateLimit:PermitLimit"] = "2" })));
        using HttpClient client = factory.CreateClient();
        using HttpResponseMessage first = await client.PostAsJsonAsync("/api/v1/auth/password-reset/request", new PasswordResetRequest("ana@example.com"));
        using HttpResponseMessage second = await client.PostAsJsonAsync("/api/v1/auth/password-reset/request", new PasswordResetRequest("ana@example.com"));
        using HttpResponseMessage third = await client.PostAsJsonAsync("/api/v1/auth/password-reset/request", new PasswordResetRequest("ana@example.com"));
        string body = await third.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("too_many_requests", root.GetProperty("code").GetString());
        Assert.Equal(2, passwordReset.RequestCount);
    }

}
