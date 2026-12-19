using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Units;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Units;

public sealed class UnitManagementCreateTests
{
    private static readonly Guid TenantA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");
    private static readonly Guid TenantB = Guid.Parse("9c0d1e2f-3a4b-4c5d-8e6f-7a8b9c0d1e2f");

    [Fact]
    public async Task Create_ValidUnit_SavesTheNormalizedUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitDetails details = UnitDatabase.CreateDetails(" ECO-01 ") with { Plate = "501-aa1" };
        UnitCommandResult result = await unitManagement.CreateAsync(details, CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.NotNull(view);
        Assert.Equal("ECO-01", view.EconomicNumber);
        Assert.Equal("501AA1", view.Plate);
        Assert.Equal(UnitOwnership.Owned, view.Ownership);
        Assert.Null(view.Lessor);
        Assert.True(view.IsActive);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Unit stored = await readContext.Set<Unit>().SingleAsync();
        Assert.Equal(view.Id, stored.Id);
        Assert.Equal(TenantA, stored.TenantId);
    }

    [Fact]
    public async Task Create_LeasedUnit_ReturnsItsLessor()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.CreateAsync(UnitDatabase.CreateLeasedDetails("ECO-02"), CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.NotNull(view);
        UnitLessor? lessor = view.Lessor;
        Assert.NotNull(lessor);
        Assert.Equal("Arrendadora del Bajio", lessor.Name);
        Assert.Equal("ABA010101AB1", lessor.Rfc);
        Assert.Equal("PT03", lessor.TransportPart);
    }

    [Fact]
    public async Task Create_ValidUnit_WritesItsAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.CreateAsync(UnitDatabase.CreateDetails("ECO-01"), CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.NotNull(view);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == view.Id);
        Assert.Equal("Unit", entry.EntityName);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(TenantA, entry.TenantId);
    }

    [Fact]
    public async Task Create_InvalidPlate_ReturnsInvalidPlateAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { Plate = "AB1" };
        UnitCommandResult result = await unitManagement.CreateAsync(details, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.InvalidPlate, result.Status);
        Assert.Null(result.Unit);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int unitCount = await readContext.Set<Unit>().CountAsync();
        Assert.Equal(0, unitCount);
    }

    [Fact]
    public async Task Create_EconomicNumberOfAnActiveUnit_ReturnsEconomicNumberTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.CreateAsync(UnitDatabase.CreateDetails(" ECO-01 "), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.EconomicNumberTaken, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int unitCount = await readContext.Set<Unit>().CountAsync();
        Assert.Equal(1, unitCount);
    }

    [Fact]
    public async Task Create_EconomicNumberOfAnInactiveUnit_SavesTheUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.DeactivateUnitAsync(options, TenantA, unit.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.CreateAsync(UnitDatabase.CreateDetails("ECO-01"), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Create_EconomicNumberOfAUnitOfAnotherCompany_SavesTheUnit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await UnitDatabase.SeedUnitAsync(options, TenantB, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.CreateAsync(UnitDatabase.CreateDetails("ECO-01"), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
    }
}
