using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Companies;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CompanyEndpointUpdateTests
{
    [Fact]
    public async Task UpdateCompany_ValidData_ReturnsOkWithTheProfile()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/company");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new CompanyRequest("Transportes Ana Norte SA de CV", "601", "36500", "America/Tijuana"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Transportes Ana Norte SA de CV", root.GetProperty("legalName").GetString());
        Assert.Equal("601", root.GetProperty("taxRegime").GetString());
        Assert.Equal("36500", root.GetProperty("fiscalPostalCode").GetString());
        Assert.Equal("America/Tijuana", root.GetProperty("timeZoneId").GetString());
    }

    [Fact]
    public async Task UpdateCompany_ValidData_RecordsTheUserInTheAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/company");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new CompanyRequest("Transportes Ana Norte SA de CV", "601", "36500", "America/Tijuana"));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "Tenant" && candidate.Operation == AuditOperation.Modified);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(membership.UserId, entry.UserId);
        Assert.Equal(membership.TenantId, entry.EntityId);
    }
}
