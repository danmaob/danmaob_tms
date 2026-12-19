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

public sealed class UnitManagementListTests
{
    private static readonly Guid TenantA = Guid.Parse("4b5c6d7e-8f9a-4b0c-9d1e-2f3a4b5c6d7e");
    private static readonly Guid TenantB = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");

    [Fact]
    public async Task List_DefaultFilter_ReturnsTheActiveUnitsByEconomicNumber()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-02");
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        Unit inactive = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-03");
        await UnitDatabase.DeactivateUnitAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(null, false, 1, 100, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal("ECO-01", result.Page.Items[0].EconomicNumber);
        Assert.Equal("ECO-02", result.Page.Items[1].EconomicNumber);
    }

    [Fact]
    public async Task List_IncludeInactive_ReturnsEveryUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        Unit inactive = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-02");
        await UnitDatabase.DeactivateUnitAsync(options, TenantA, inactive.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.False(result.Page.Items[1].IsActive);
    }

    [Fact]
    public async Task List_SearchByEconomicNumber_ReturnsTheMatchingUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.SeedUnitAsync(options, TenantA, "TR-07");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(" TR- ", false, 1, 100, CancellationToken.None);
        Assert.Equal(1, result.Page.TotalCount);
        Assert.Equal("TR-07", result.Page.Items[0].EconomicNumber);
    }

    [Fact]
    public async Task List_SearchByPlate_ReturnsEveryActiveUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.SeedUnitAsync(options, TenantA, "TR-07");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync("501AA", false, 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
    }

    [Fact]
    public async Task List_SecondPage_SkipsTheFirstUnits()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-02");
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(null, false, 2, 1, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Single(result.Page.Items);
        Assert.Equal("ECO-02", result.Page.Items[0].EconomicNumber);
    }

    [Fact]
    public async Task List_PageZero_ReturnsInvalidPage()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(null, false, 0, 100, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.InvalidPage, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_UnitsOfAnotherCompany_AreNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantB, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitListResult result = await unitManagement.ListAsync(null, true, 1, 100, CancellationToken.None);
        Assert.Equal(0, result.Page.TotalCount);
    }
}
