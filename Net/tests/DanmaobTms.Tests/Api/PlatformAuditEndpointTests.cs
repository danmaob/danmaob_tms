using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAuditEndpointTests
{
    [Fact]
    public async Task ListAudit_PlatformToken_ReturnsTheEntries()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext seedContext = SessionDatabase.CreateContext(options);
        seedContext.Set<PlatformAuditEntry>().Add(new PlatformAuditEntry(PlatformEndpoints.AdminA, "Tenant", Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a"), AuditOperation.Created, null, "new values", SessionDatabase.Now));
        await seedContext.SaveChangesAsync();
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/audit");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, root.GetArrayLength());
        Assert.Equal("Tenant", root[0].GetProperty("entityName").GetString());
        Assert.Equal("Created", root[0].GetProperty("operation").GetString());
    }

    [Fact]
    public async Task ExportAudit_PlatformToken_ReturnsTheCsvFile()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext seedContext = SessionDatabase.CreateContext(options);
        seedContext.Set<PlatformAuditEntry>().Add(new PlatformAuditEntry(PlatformEndpoints.AdminA, "Tenant", Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a"), AuditOperation.Created, null, "new values", SessionDatabase.Now));
        await seedContext.SaveChangesAsync();
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/audit/csv");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueToken(factory));
        using HttpResponseMessage response = await client.SendAsync(request);
        string csv = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("Fecha,SuperAdmin,Entidad,IdEntidad,Operacion,ValoresAnteriores,ValoresNuevos\n", csv);
        Assert.Contains("\"new values\"", csv);
    }

    [Fact]
    public async Task ListAudit_CompanyToken_ReturnsUnauthorized()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = PlatformEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/platform/audit");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", PlatformEndpoints.IssueCompanyToken(factory));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthorized", root.GetProperty("code").GetString());
    }
}
