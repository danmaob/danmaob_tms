using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Units;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Units;

public sealed class UnitManagementStateTests
{
    private static readonly Guid TenantA = Guid.Parse("2f3a4b5c-6d7e-4f8a-9b9c-0d1e2f3a4b5c");
    private static readonly Guid TenantB = Guid.Parse("3a4b5c6d-7e8f-4a9b-8c0d-1e2f3a4b5c6d");

    [Fact]
    public async Task Deactivate_ActiveUnit_KeepsItInactive()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.DeactivateAsync(unit.Id, CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.NotNull(view);
        Assert.False(view.IsActive);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Unit stored = await readContext.Set<Unit>().SingleAsync();
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task Deactivate_UnitOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantB, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.DeactivateAsync(unit.Id, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task Reactivate_InactiveUnit_KeepsItActive()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.DeactivateUnitAsync(options, TenantA, unit.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.ReactivateAsync(unit.Id, CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.NotNull(view);
        Assert.True(view.IsActive);
    }

    [Fact]
    public async Task Reactivate_EconomicNumberTakenMeanwhile_ReturnsEconomicNumberTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.DeactivateUnitAsync(options, TenantA, unit.Id);
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.ReactivateAsync(unit.Id, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.EconomicNumberTaken, result.Status);
    }

    [Fact]
    public async Task Get_UnitOfAnotherCompany_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantB, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitView? view = await unitManagement.GetAsync(unit.Id, CancellationToken.None);
        Assert.Null(view);
    }
}
