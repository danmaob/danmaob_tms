using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Routes;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Routes;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Routes;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class RouteEndpointCommandTests
{
    private static readonly Guid OtherTenantId = Guid.Parse("6f7a8b9c-0d1e-4f2a-9b3c-5d6e7f8a9b0c");

    [Fact]
    public async Task CreateRoute_ValidData_ReturnsCreatedWithTheRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest(" Irapuato - Laredo ", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", null, 120));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Irapuato - Laredo", root.GetProperty("name").GetString());
        Assert.Equal("Nuevo Laredo, Tamps.", root.GetProperty("destination").GetString());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("distanceKm").ValueKind);
        Assert.Equal(120, root.GetProperty("destinationTravelMinutes").GetInt32());
        Assert.True(root.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task CreateRoute_ValidData_RecordsTheUserInTheAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        Guid routeId = document.RootElement.GetProperty("id").GetGuid();
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == routeId);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(membership.UserId, entry.UserId);
    }

    [Fact]
    public async Task CreateRoute_WithoutTravelTime_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_route_travel_time", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateRoute_NameOfAnActiveRoute_ReturnsConflict()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("route_name_taken", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task GetRoute_RouteOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, OtherTenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes/" + route.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateRoute_ValidData_ReturnsOkWithTheRoute()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest("Celaya - Laredo", "Celaya, Gto.", "Nuevo Laredo, Tamps.", 830, 100));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Celaya - Laredo", root.GetProperty("name").GetString());
        Assert.Equal(830, root.GetProperty("distanceKm").GetInt32());
    }

    [Fact]
    public async Task DeactivateRoute_ActiveRoute_HidesItFromTheList()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        string token = RoleEndpoints.IssueToken(factory, membership);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes/" + route.Id + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage response = await client.SendAsync(request);
        using HttpRequestMessage listRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes");
        listRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage listResponse = await client.SendAsync(listRequest);
        string body = await listResponse.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, root.GetProperty("totalCount").GetInt32());
    }
}
