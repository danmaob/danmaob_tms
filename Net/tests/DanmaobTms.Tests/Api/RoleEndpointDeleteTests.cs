using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class RoleEndpointDeleteTests
{
    [Fact]
    public async Task DeleteRole_UnassignedRole_ReturnsNoContent()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Role yard = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Patio", false, [Permissions.VehiclesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/roles/" + yard.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteRole_AssignedRole_ReturnsRoleInUse()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Role yard = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Patio", false, [Permissions.VehiclesView]);
        await RoleDatabase.AssignAsync(options, membership, yard);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/roles/" + yard.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("role_in_use", root.GetProperty("code").GetString());
    }
}
