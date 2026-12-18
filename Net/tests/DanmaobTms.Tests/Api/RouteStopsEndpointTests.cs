using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Routes;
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

public sealed class RouteStopsEndpointTests
{
    [Fact]
    public async Task ReplaceStops_ValidStops_ReturnsTheRouteWithItsStops()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteStopsRequest([new StopRequest("Gasolinera Queretaro", 180, 30), new StopRequest("Caseta San Luis", 120, 0)]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Irapuato - Laredo", root.GetProperty("route").GetProperty("name").GetString());
        Assert.Equal(2, root.GetProperty("stops").GetArrayLength());
        Assert.Equal(2, root.GetProperty("stops")[1].GetProperty("position").GetInt32());
        Assert.Equal("Caseta San Luis", root.GetProperty("stops")[1].GetProperty("name").GetString());
        Assert.Equal(120, root.GetProperty("stops")[1].GetProperty("travelMinutes").GetInt32());
    }

    [Fact]
    public async Task ReplaceStops_ThenGetTheRoute_ReturnsTheStopsInTheirNewOrder()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        await RouteDatabase.SeedStopAsync(options, membership.TenantId, route.Id, 1, "Caseta San Luis");
        await RouteDatabase.SeedStopAsync(options, membership.TenantId, route.Id, 2, "Gasolinera Queretaro");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        string token = RoleEndpoints.IssueToken(factory, membership);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(new RouteStopsRequest([new StopRequest("Gasolinera Queretaro", 180, 30), new StopRequest("Caseta San Luis", 120, 0)]));
        using HttpResponseMessage response = await client.SendAsync(request);
        using HttpRequestMessage getRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/routes/" + route.Id);
        getRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage getResponse = await client.SendAsync(getRequest);
        string body = await getResponse.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.Equal("Gasolinera Queretaro", root.GetProperty("stops")[0].GetProperty("name").GetString());
        Assert.Equal(30, root.GetProperty("stops")[0].GetProperty("dwellMinutes").GetInt32());
        Assert.Equal("Caseta San Luis", root.GetProperty("stops")[1].GetProperty("name").GetString());
    }

    [Fact]
    public async Task ReplaceStops_WithoutTheList_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteStopsRequest(null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_route_stop", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReplaceStops_StopWithoutDwell_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteStopsRequest([new StopRequest("Caseta San Luis", 120, null)]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_route_stop", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReplaceStops_MoreThanTheCompanyMax_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        await RouteDatabase.SeedPolicyAsync(options, membership.TenantId, 1);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteStopsRequest([new StopRequest("Gasolinera Queretaro", 180, 30), new StopRequest("Caseta San Luis", 120, 0)]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("too_many_route_stops", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReplaceStops_UserWithoutRoutesManage_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de rutas", false, [Permissions.RoutesView]);
        Route route = await RouteDatabase.SeedRouteAsync(options, membership.TenantId, "Irapuato - Laredo");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/routes/" + route.Id + "/stops");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RouteStopsRequest([new StopRequest("Caseta San Luis", 120, 0)]));
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
