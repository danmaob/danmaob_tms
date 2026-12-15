using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Api.Users;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class UserEndpointCommandTests
{
    private static readonly Guid MissingRoleId = Guid.Parse("9c0d1e2f-3a4b-4c5d-9e6f-7a8b9c0d1e2f");

    [Fact]
    public async Task ListUsers_UserWithUsersView_ReturnsTheUsers()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta", false, [Permissions.UsersView]);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, root.GetArrayLength());
        Assert.Equal("Ana", root[0].GetProperty("displayName").GetString());
    }

    [Fact]
    public async Task CreateUser_ValidRequest_ReturnsCreatedAndSendsTheLink()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        Role traffic = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Trafico", false, [Permissions.TripsView]);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UserCreateRequest("luis@example.com", "Luis", [traffic.Id]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("luis@example.com", root.GetProperty("email").GetString());
        Assert.Equal("Luis", root.GetProperty("displayName").GetString());
        Assert.True(root.GetProperty("isActive").GetBoolean());
        Assert.Equal(traffic.Id, root.GetProperty("roleIds")[0].GetGuid());
        Assert.Equal("luis@example.com", passwordReset.RequestedEmail);
    }

    [Fact]
    public async Task CreateUser_TakenEmail_ReturnsEmailTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UserCreateRequest(SessionDatabase.Email, "Ana Dos", []));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("email_taken", root.GetProperty("code").GetString());
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task UpdateUser_UnknownRole_ReturnsUnknownRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, "/api/v1/users/" + membership.UserId);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UserUpdateRequest("Ana", [MissingRoleId]));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("unknown_role", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CreateUser_WithoutUsersManage_ReturnsForbidden()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, "Consulta", false, [Permissions.UsersView]);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, passwordReset);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        request.Content = JsonContent.Create(new UserCreateRequest("luis@example.com", "Luis", []));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("forbidden", root.GetProperty("code").GetString());
        Assert.Equal(0, passwordReset.RequestCount);
    }
}
