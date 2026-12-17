using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Customers;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Customers;
using DanmaobTms.Tests.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CustomerEndpointCommandTests
{
    private static readonly Guid OtherTenantId = Guid.Parse("0a1b2c3d-4e5f-4a6b-9c7d-9e0f1a2b3c4d");

    [Fact]
    public async Task CreateCustomer_ValidData_ReturnsCreatedWithTheCustomer()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new CustomerRequest("abc010101ab1", "Transportes del Bajio", "601", "37000", "g03", null, null, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("ABC010101AB1", root.GetProperty("rfc").GetString());
        Assert.Equal("G03", root.GetProperty("cfdiUse").GetString());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("taxResidence").ValueKind);
        Assert.Equal(30, root.GetProperty("creditDays").GetInt32());
        Assert.True(root.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task CreateCustomer_ValidData_RecordsTheUserInTheAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new CustomerRequest("ABC010101AB1", "Transportes del Bajio", "601", "37000", "G03", null, null, null));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "Customer" && candidate.Operation == AuditOperation.Created);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(membership.UserId, entry.UserId);
    }

    [Fact]
    public async Task GetCustomer_CustomerOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, OtherTenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/customers/" + customer.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task UpdateCustomer_ValidData_ReturnsOkWithTheCustomer()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/customers/" + customer.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new CustomerRequest("ABC010101AB1", "Alfa Transportes del Centro", "601", "37000", "G03", null, null, 60));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(customer.Id, root.GetProperty("id").GetGuid());
        Assert.Equal("Alfa Transportes del Centro", root.GetProperty("legalName").GetString());
        Assert.Equal(60, root.GetProperty("creditDays").GetInt32());
    }

    [Fact]
    public async Task DeactivateCustomer_ActiveCustomer_HidesItFromTheList()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        string token = RoleEndpoints.IssueToken(factory, membership);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers/" + customer.Id + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage response = await client.SendAsync(request);
        using HttpRequestMessage listRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/customers");
        listRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage listResponse = await client.SendAsync(listRequest);
        string body = await listResponse.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(0, root.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task ReactivateCustomer_RfcTakenByAnActiveCustomer_ReturnsConflict()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer previous = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        await CustomerDatabase.DeactivateCustomerAsync(options, membership.TenantId, previous.Id);
        await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes Nueva");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers/" + previous.Id + "/reactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("customer_rfc_taken", root.GetProperty("code").GetString());
    }
}
