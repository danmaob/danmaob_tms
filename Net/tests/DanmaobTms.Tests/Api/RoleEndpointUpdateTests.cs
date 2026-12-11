using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Roles;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class RoleEndpointUpdateTests
{
    private static readonly Guid MissingRoleId = Guid.Parse("3c4d5e6f-7a8b-4c9d-8e1f-2a3b4c5d6e7f");

    [Fact]
    public async Task UpdateRole_EditableRole_ReturnsOkWithTheRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Role yard = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Patio", false, [Permissions.VehiclesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/roles/" + yard.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RoleRequest("Taller", [Permissions.VehiclesManage]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Taller", root.GetProperty("name").GetString());
        Assert.Equal("Vehicles.Manage", root.GetProperty("permissions")[0].GetString());
    }

    [Fact]
    public async Task UpdateRole_Administrator_ReturnsSystemRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Role administrator = await readContext.Set<Role>().SingleAsync();
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/roles/" + administrator.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RoleRequest("Jefe", [Permissions.VehiclesView]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("system_role", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateRole_MissingRole_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/roles/" + MissingRoleId);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new RoleRequest("Patio", [Permissions.VehiclesView]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }
}
