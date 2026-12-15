using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Users;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class UserEndpointActivationTests
{
    private static readonly Guid MissingUserId = Guid.Parse("0d1e2f3a-4b5c-4d6e-8f7a-8b9c0d1e2f3a");

    [Fact]
    public async Task DeactivateUser_OtherUser_ReturnsNoContent()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, membership, "beto@example.com", "Beto");
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, new FakePasswordReset(PasswordResetStatus.Succeeded));
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users/" + beto.UserId + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == beto.Id);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(storedMembership.IsActive);
    }

    [Fact]
    public async Task DeactivateUser_CurrentUser_ReturnsSelfDeactivation()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, new FakePasswordReset(PasswordResetStatus.Succeeded));
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users/" + membership.UserId + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("self_deactivation", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task DeactivateUser_LastAdministrator_ReturnsLastAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, membership, "beto@example.com", "Beto");
        Role userManager = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, "Usuarios", false, [Permissions.UsersManage]);
        await RoleDatabase.AssignAsync(options, beto, userManager);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, new FakePasswordReset(PasswordResetStatus.Succeeded));
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users/" + membership.UserId + "/deactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, beto));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("last_administrator", root.GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReactivateUser_MissingUser_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await RoleEndpoints.SeedUserWithRoleAsync(options, RoleTemplates.AdministratorName, true, []);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = UserEndpoints.CreateFactory(baseFactory, options, new FakePasswordReset(PasswordResetStatus.Succeeded));
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/users/" + MissingUserId + "/reactivate");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", RoleEndpoints.IssueToken(factory, membership));
        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);
        JsonElement root = document.RootElement;
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("not_found", root.GetProperty("code").GetString());
    }
}
