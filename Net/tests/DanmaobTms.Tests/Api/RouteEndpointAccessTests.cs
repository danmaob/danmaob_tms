using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Routes;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Routes;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class RouteEndpointAccessTests
{
    [Fact]
    public async Task ListRoutes_UserWithRoutesView_ReturnsTheFirstPage()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de rutas", false, [Permissions.RoutesView]);
        await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, root.GetProperty("page").GetInt32());
        Assert.Equal(100, root.GetProperty("pageSize").GetInt32());
        Assert.Equal(1, root.GetProperty("totalCount").GetInt32());
        Assert.Equal("Irapuato - Laredo", root.GetProperty("items")[0].GetProperty("name").GetString());
        Assert.Equal(860, root.GetProperty("items")[0].GetProperty("distanceKm").GetInt32());
    }

    [Fact]
    public async Task ListRoutes_UserWithoutRoutesView_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Clientes", false, [Permissions.CustomersView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("forbidden", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateRoute_UserWithOnlyRoutesView_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de rutas", false, [Permissions.RoutesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/routes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteRequest("Irapuato - Laredo", "Irapuato, Gto.", "Nuevo Laredo, Tamps.", 860, 120));
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ListRoutes_PageZero_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de rutas", false, [Permissions.RoutesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes?page=0");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_page", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ListRoutes_UnreadablePage_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de rutas", false, [Permissions.RoutesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes?page=abc");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_route_filter", root.GetProperty("code").GetString());
    }
}
