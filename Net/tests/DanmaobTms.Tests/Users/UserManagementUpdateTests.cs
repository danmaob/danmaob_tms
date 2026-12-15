using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Users;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Users;
using DanmaobTms.Tests.Api;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Users;

public sealed class UserManagementUpdateTests
{
    private static readonly Guid MissingUserId = Guid.Parse("7a8b9c0d-1e2f-4a3b-9c4d-5e6f7a8b9c0d");

    [Fact]
    public async Task List_TwoUsers_ReturnsThemOrderedByName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        IReadOnlyList<UserSummary> users = await userManagement.ListAsync(CancellationToken.None);
        Assert.Equal(2, users.Count);
        Assert.Equal("Ana", users[0].DisplayName);
        Assert.Equal("Beto", users[1].DisplayName);
        Assert.Equal(beto.UserId, users[1].Id);
    }

    [Fact]
    public async Task Update_NameAndRoles_RenamesAndReplacesTheRoles()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        Role traffic = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Trafico", false, [Permissions.TripsView]);
        Role billing = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Facturacion", false, [Permissions.InvoicesView]);
        await RoleDatabase.AssignAsync(options, beto, traffic);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.UpdateAsync(beto.UserId, "  Beto Ruiz ", [billing.Id], CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        User stored = await readContext.Set<User>().SingleAsync(candidate => candidate.Id == beto.UserId);
        List<MembershipRole> storedRoles = await readContext.Set<MembershipRole>().Where(candidate => candidate.MembershipId == beto.Id).ToListAsync();
        UserSummary? summary = result.User;
        Assert.Equal(UserCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal("Beto Ruiz", summary.DisplayName);
        Assert.Equal(billing.Id, Assert.Single(summary.RoleIds));
        Assert.Equal("Beto Ruiz", stored.DisplayName);
        Assert.Equal(billing.Id, Assert.Single(storedRoles).RoleId);
    }

    [Fact]
    public async Task Update_MissingUser_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.UpdateAsync(MissingUserId, "Luis", [], CancellationToken.None);
        Assert.Equal(UserCommandStatus.NotFound, result.Status);
        Assert.Null(result.User);
    }

    [Fact]
    public async Task Update_LastAdministratorWithoutTheRole_ReturnsLastAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        Role administratorRole = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, RoleTemplates.AdministratorName, true, []);
        Role traffic = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Trafico", false, [Permissions.TripsView]);
        await RoleDatabase.AssignAsync(options, administrator, administratorRole);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.UpdateAsync(administrator.UserId, "Ana", [traffic.Id], CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        MembershipRole storedRole = await readContext.Set<MembershipRole>().SingleAsync(candidate => candidate.MembershipId == administrator.Id);
        Assert.Equal(UserCommandStatus.LastAdministrator, result.Status);
        Assert.Equal(administratorRole.Id, storedRole.RoleId);
    }

    [Fact]
    public async Task Update_AdministratorWithAnotherAdministrator_RemovesTheRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        Role administratorRole = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, RoleTemplates.AdministratorName, true, []);
        Role traffic = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Trafico", false, [Permissions.TripsView]);
        await RoleDatabase.AssignAsync(options, administrator, administratorRole);
        await RoleDatabase.AssignAsync(options, beto, administratorRole);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.UpdateAsync(beto.UserId, "Beto", [traffic.Id], CancellationToken.None);
        UserSummary? summary = result.User;
        Assert.Equal(UserCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal(traffic.Id, Assert.Single(summary.RoleIds));
    }
}
