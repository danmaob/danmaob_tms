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

public sealed class UserManagementCreateTests
{
    private static readonly Guid TenantB = Guid.Parse("6f7a8b9c-0d1e-4f2a-8b3c-4d5e6f7a8b9c");

    [Fact]
    public async Task Create_ValidUser_SavesTheUserAndSendsTheLink()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        Role traffic = await RoleDatabase.SeedRoleAsync(options, administrator.TenantId, "Trafico", false, [Permissions.TripsView]);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, passwordReset, new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.CreateAsync("  Luis@Example.com ", "  Luis  ", [traffic.Id], "10.0.0.1", CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        User stored = await readContext.Set<User>().SingleAsync(candidate => candidate.Email == "luis@example.com");
        TenantMembership storedMembership = await readContext.Set<TenantMembership>().SingleAsync(candidate => candidate.UserId == stored.Id);
        UserSummary? summary = result.User;
        Assert.Equal(UserCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal(stored.Id, summary.Id);
        Assert.Equal("luis@example.com", summary.Email);
        Assert.Equal("Luis", summary.DisplayName);
        Assert.True(summary.IsActive);
        Assert.Equal(traffic.Id, Assert.Single(summary.RoleIds));
        Assert.Null(stored.PasswordHash);
        Assert.True(storedMembership.IsActive);
        Assert.Equal("luis@example.com", passwordReset.RequestedEmail);
    }

    [Fact]
    public async Task Create_InvalidEmail_ReturnsInvalidEmailAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, passwordReset, new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.CreateAsync("luis.example.com", "Luis", [], null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        int storedUsers = await readContext.Set<User>().CountAsync();
        Assert.Equal(UserCommandStatus.InvalidEmail, result.Status);
        Assert.Null(result.User);
        Assert.Equal(1, storedUsers);
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task Create_BlankName_ReturnsInvalidName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, passwordReset, new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.CreateAsync("luis@example.com", "   ", [], null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        int storedUsers = await readContext.Set<User>().CountAsync();
        Assert.Equal(UserCommandStatus.InvalidName, result.Status);
        Assert.Equal(1, storedUsers);
    }

    [Fact]
    public async Task Create_RoleOfAnotherCompany_ReturnsUnknownRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        Role foreignRole = await RoleDatabase.SeedRoleAsync(options, TenantB, "Trafico", false, [Permissions.TripsView]);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, passwordReset, new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.CreateAsync("luis@example.com", "Luis", [foreignRole.Id], null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, administrator.TenantId);
        int storedUsers = await readContext.Set<User>().CountAsync();
        Assert.Equal(UserCommandStatus.UnknownRole, result.Status);
        Assert.Equal(1, storedUsers);
    }

    [Fact]
    public async Task Create_TakenEmail_ReturnsEmailTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership administrator = await SessionDatabase.SeedUserAsync(options);
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = RoleDatabase.CreateContext(options, administrator.TenantId);
        UserManagement userManagement = UserDatabase.CreateManagement(context, administrator.TenantId, administrator.UserId, passwordReset, new RecordingSessionRenewal());
        UserCommandResult result = await userManagement.CreateAsync("ANA@example.com", "Ana Dos", [], null, CancellationToken.None);
        Assert.Equal(UserCommandStatus.EmailTaken, result.Status);
        Assert.Equal(0, passwordReset.RequestCount);
    }
}
