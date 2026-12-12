using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Branches;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Branches;
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class BranchEndpointAccessTests
{
    [Fact]
    public async Task ListBranches_UserWithBranchesView_ReturnsTheBranches()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de sucursales", false, [Permissions.BranchesView]);
        await BranchDatabase.SeedBranchAsync(options, membership.TenantId, "Matriz", true, "OS", "V", "A");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, root.GetArrayLength());
        Assert.Equal("Matriz", root[0].GetProperty("name").GetString());
        Assert.True(root[0].GetProperty("isMain").GetBoolean());
        Assert.Equal("V", root[0].GetProperty("tripSeries").GetString());
    }

    [Fact]
    public async Task ListBranches_UserWithoutBranchesView_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Trafico", false, [Permissions.TripsView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("forbidden", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ListBranches_TokenWithEmptyCompany_ReturnsTenantNotResolved()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueTokenWithEmptyCompany(membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("tenant_not_resolved", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateBranch_UserWithOnlyBranchesView_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta de sucursales", false, [Permissions.BranchesView]);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon", "37000", "Blvd Lopez Mateos", "500", null, "Centro", "Leon", "Guanajuato", "osl", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("forbidden", root.GetProperty("code").GetString());
    }
}
