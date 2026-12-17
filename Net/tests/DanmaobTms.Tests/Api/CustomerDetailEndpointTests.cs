using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Customers;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Customers;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CustomerDetailEndpointTests
{
    [Fact]
    public async Task CreateContact_ValidData_ReturnsCreatedWithTheContact()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers/" + customer.Id + "/contacts");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new ContactRequest("Maria Lopez", "Cobranza@Cliente.mx", "+52 462 123 4567", true));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Maria Lopez", root.GetProperty("name").GetString());
        Assert.Equal("cobranza@cliente.mx", root.GetProperty("email").GetString());
        Assert.True(root.GetProperty("isBilling").GetBoolean());
    }

    [Fact]
    public async Task ListContacts_UnknownCustomer_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/customers/" + Guid.NewGuid() + "/contacts");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateContact_InvalidPhone_ReturnsBadRequest()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers/" + customer.Id + "/contacts");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new ContactRequest("Maria Lopez", null, "462.123", false));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_phone", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task DeleteContact_Contact_ReturnsNoContentAndRemovesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        CustomerContact contact = await CustomerDatabase.SeedContactAsync(options, membership.TenantId, customer.Id, "Ana Diaz");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/customers/" + customer.Id + "/contacts/" + contact.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        int contactCount = await readContext.Set<CustomerContact>().CountAsync();
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(0, contactCount);
    }

    [Fact]
    public async Task CreateAddress_ValidData_ReturnsCreatedWithTheAddress()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/customers/" + customer.Id + "/addresses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new AddressRequest("Planta Silao", "36100", "Av. Industrial", "120", null, "Parque Industrial", "Silao", "Guanajuato"));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Planta Silao", root.GetProperty("name").GetString());
        Assert.Equal("36100", root.GetProperty("postalCode").GetString());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("interiorNumber").ValueKind);
    }

    [Fact]
    public async Task DeactivateAddress_Address_HidesItFromTheList()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Customer customer = await CustomerDatabase.SeedCustomerAsync(options, membership.TenantId, "ABC010101AB1", "Alfa Transportes");
        CustomerAddress address = await CustomerDatabase.SeedAddressAsync(options, membership.TenantId, customer.Id, "Planta Silao");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = RoleEndpoints.CreateFactory(baseFactory, options);
        using HttpClient client = AuthFakes.CreateClient(factory);
        string token = RoleEndpoints.IssueToken(factory, membership);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Delete, "/api/v1/customers/" + customer.Id + "/addresses/" + address.Id);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage response = await client.SendAsync(request);
        using HttpRequestMessage listRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/customers/" + customer.Id + "/addresses");
        listRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using HttpResponseMessage listResponse = await client.SendAsync(listRequest);
        string body = await listResponse.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(0, root.GetArrayLength());
    }
}
