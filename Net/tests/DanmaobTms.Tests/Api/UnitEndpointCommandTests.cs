using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Units;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Units;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class UnitEndpointCommandTests
{
    private static readonly Guid OtherTenantId = Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a");

    [Fact]
    public async Task CreateUnit_LeasedUnit_ReturnsCreatedWithItsLessor()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/units");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UnitRequest(" ECO-02 ", "Freightliner", null, "tpaf01", "PER-1", "T3S2", 9.8m, "502-bb2", 2023, "Seguros Atlas", "RC-654321", null, null, UnitOwnership.Leased, new LessorRequest("Texas Leasing", null, "123456789", "usa", "PT03")));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("ECO-02", root.GetProperty("economicNumber").GetString());
        Assert.Equal("TPAF01", root.GetProperty("permitType").GetString());
        Assert.Equal("502BB2", root.GetProperty("plate").GetString());
        Assert.Equal(2, root.GetProperty("ownership").GetInt32());
        Assert.Equal("Texas Leasing", root.GetProperty("lessor").GetProperty("name").GetString());
        Assert.Equal("USA", root.GetProperty("lessor").GetProperty("taxResidence").GetString());
        Assert.True(root.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task CreateUnit_ValidData_RecordsTheUserInTheAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/units");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UnitRequest("ECO-01", null, null, "TPAF01", "PER-1", "T3S2", 9.5m, "501AA1", 2022, "Seguros Atlas", "RC-123456", null, null, UnitOwnership.Owned, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        Guid unitId = document.RootElement.GetProperty("id").GetGuid();
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == unitId);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(membership.UserId, entry.UserId);
    }

    [Fact]
    public async Task CreateUnit_WithoutOwnership_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/units");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UnitRequest("ECO-01", null, null, "TPAF01", "PER-1", "T3S2", 9.5m, "501AA1", 2022, "Seguros Atlas", "RC-123456", null, null, null, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_lessor", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateUnit_EconomicNumberTaken_ReturnsConflict()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/units");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UnitRequest("ECO-01", null, null, "TPAF01", "PER-1", "T3S2", 9.5m, "501AA1", 2022, "Seguros Atlas", "RC-123456", null, null, UnitOwnership.Owned, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("economic_number_taken", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateUnit_UnitOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, OtherTenantId, "ECO-01");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/units/" + unit.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UnitRequest("ECO-01", null, null, "TPAF01", "PER-1", "T3S2", 9.5m, "501AA1", 2022, "Seguros Atlas", "RC-123456", null, null, UnitOwnership.Owned, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task DeactivateUnit_ActiveUnit_ReturnsItInactive()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Unidades", false, [Permissions.VehiclesView, Permissions.VehiclesManage]);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/units/" + unit.Id + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(root.GetProperty("isActive").GetBoolean());
    }
}
