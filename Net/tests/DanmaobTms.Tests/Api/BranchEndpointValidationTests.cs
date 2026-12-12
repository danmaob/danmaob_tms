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
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class BranchEndpointValidationTests
{
    [Fact]
    public async Task CreateBranch_BlankName_ReturnsInvalidBranchName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("   ", "37000", null, null, null, null, null, null, "OSL", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_branch_name", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateBranch_ShortPostalCode_ReturnsInvalidPostalCode()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon", "3700", null, null, null, null, null, null, "OSL", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_postal_code", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateBranch_LongStreet_ReturnsInvalidAddress()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon", "37000", new string('A', 101), null, null, null, null, null, "OSL", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_address", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateBranch_SeriesWithDash_ReturnsInvalidSeries()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon", "37000", null, null, null, null, null, null, "OS-L", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_series", root.GetProperty("code").GetString());
    }
}
