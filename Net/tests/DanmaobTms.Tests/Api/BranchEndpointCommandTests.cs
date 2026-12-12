using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Branches;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Branches;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class BranchEndpointCommandTests
{
    [Fact]
    public async Task CreateBranch_ValidData_ReturnsCreatedWithTheBranch()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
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
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Leon", root.GetProperty("name").GetString());
        Assert.False(root.GetProperty("isMain").GetBoolean());
        Assert.Equal("37000", root.GetProperty("postalCode").GetString());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("interiorNumber").ValueKind);
        Assert.Equal("OSL", root.GetProperty("serviceOrderSeries").GetString());
    }

    [Fact]
    public async Task CreateBranch_ValidData_RecordsTheUserInTheAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/branches");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon", "37000", "Blvd Lopez Mateos", "500", null, "Centro", "Leon", "Guanajuato", "osl", "VL", "FL"));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "Branch" && candidate.Operation == AuditOperation.Created);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(membership.UserId, entry.UserId);
    }

    [Fact]
    public async Task UpdateBranch_ValidData_ReturnsOkWithTheBranch()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Branch branch = await BranchDatabase.SeedBranchAsync(options, membership.TenantId, "Leon", false, "OSL", "VL", "FL");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/branches/" + branch.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new BranchRequest("Leon Centro", "37000", "Blvd Lopez Mateos", "500", null, "Centro", "Leon", "Guanajuato", "OSL", "VL", "FL2"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(branch.Id, root.GetProperty("id").GetGuid());
        Assert.Equal("Leon Centro", root.GetProperty("name").GetString());
        Assert.Equal("FL2", root.GetProperty("invoiceSeries").GetString());
    }

    [Fact]
    public async Task DeactivateBranch_SecondaryBranch_ReturnsNoContent()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Branch branch = await BranchDatabase.SeedBranchAsync(options, membership.TenantId, "Leon", false, "OSL", "VL", "FL");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/branches/" + branch.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Branch stored = await readContext.Set<Branch>().SingleAsync(candidate => candidate.Id == branch.Id);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(stored.IsActive);
    }
}
