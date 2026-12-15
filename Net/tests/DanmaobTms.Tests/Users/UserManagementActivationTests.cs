using System;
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

public sealed class UserManagementActivationTests
{
    private static readonly Guid MissingUserId = Guid.Parse("8b9c0d1e-2f3a-4b4c-8d5e-6f7a8b9c0d1e");

    [Fact]
    public async Task Deactivate_OtherUser_DeactivatesTheAccessAndRevokesTheSessions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        RecordingSessionRenewal sessionRenewal = new RecordingSessionRenewal();
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), sessionRenewal);
        UserCommandStatus status = await userManagement.DeactivateAsync(beto.UserId, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == beto.Id);
        User storedUser = await readContext.Set<User>().SingleAsync(candidate => candidate.Id == beto.UserId);
        Assert.Equal(UserCommandStatus.Succeeded, status);
        Assert.False(storedMembership.IsActive);
        Assert.True(storedUser.IsActive);
        Assert.Equal(beto.UserId, Assert.Single(sessionRenewal.RevokedUserIds));
    }

    [Fact]
    public async Task Deactivate_CurrentUser_ReturnsSelfDeactivation()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        RecordingSessionRenewal sessionRenewal = new RecordingSessionRenewal();
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), sessionRenewal);
        UserCommandStatus status = await userManagement.DeactivateAsync(administrator.UserId, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == administrator.Id);
        Assert.Equal(UserCommandStatus.SelfDeactivation, status);
        Assert.True(storedMembership.IsActive);
        Assert.Empty(sessionRenewal.RevokedUserIds);
    }

    [Fact]
    public async Task Deactivate_LastActiveAdministrator_ReturnsLastAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        Role administratorRole = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, RoleTemplates.AdministratorName, true, []);
        Role userManager = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Usuarios", false, [Permissions.UsersManage]);
        await RoleDatabase.AssignAsync(options, administrator, administratorRole);
        await RoleDatabase.AssignAsync(options, beto, userManager);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, beto.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandStatus status = await userManagement.DeactivateAsync(administrator.UserId, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == administrator.Id);
        Assert.Equal(UserCommandStatus.LastAdministrator, status);
        Assert.True(storedMembership.IsActive);
    }

    [Fact]
    public async Task Deactivate_MissingUser_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandStatus status = await userManagement.DeactivateAsync(MissingUserId, CancellationToken.None);
        Assert.Equal(UserCommandStatus.NotFound, status);
    }

    [Fact]
    public async Task Reactivate_DeactivatedUser_ActivatesTheAccess()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        TenantMembership beto = await UserDatabase.SeedMemberAsync(options, administrator, "beto@example.com", "Beto");
        await SessionDatabase.DeactivateMembershipAsync(options, beto);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandStatus status = await userManagement.ReactivateAsync(beto.UserId, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.Id == beto.Id);
        Assert.Equal(UserCommandStatus.Succeeded, status);
        Assert.True(storedMembership.IsActive);
    }

    [Fact]
    public async Task Reactivate_MissingUser_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, new FakePasswordReset(PasswordResetStatus.Succeeded), new RecordingSessionRenewal());
        UserCommandStatus status = await userManagement.ReactivateAsync(MissingUserId, CancellationToken.None);
        Assert.Equal(UserCommandStatus.NotFound, status);
    }
}
