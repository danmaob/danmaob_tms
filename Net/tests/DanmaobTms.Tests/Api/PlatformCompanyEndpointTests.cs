using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformCompanyEndpointTests
{
    [Fact]
    public async Task CreateCompany_PlatformToken_ReturnsCreatedWithTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        Tenant tenant = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(tenant.Id, root.GetProperty("tenantId").GetGuid());
        Assert.Equal("luis@example.com", passwordReset.RequestedEmail);
    }

    [Fact]
    public async Task CreateCompany_PlatformToken_RecordsTheAdministratorInThePlatformAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        PlatformAuditEntry entry = await readContext.Set<PlatformAuditEntry>().SingleAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(PlatformEndpoints.AdminA, entry.PlatformAdminId);
    }

    [Fact]
    public async Task CreateCompany_CompanyToken_ReturnsUnauthorized()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueCompanyToken(factory));
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task CreateCompany_WithoutToken_ReturnsUnauthorized()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateCompany_InvalidRfc_ReturnsInvalidRfc()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE0101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_rfc", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateCompany_RegisteredEmail_ReturnsEmailTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        await SessionDatabase.SeedUserAsync(options);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/platform/companies");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        request.Content = JsonContent.Create(new CompanyOnboardingRequest("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "ana@example.com", "Ana Leon"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("email_taken", root.GetProperty("code").GetString());
    }
}
