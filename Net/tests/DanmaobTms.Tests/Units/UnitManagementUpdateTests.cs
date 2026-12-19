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

public sealed class UnitManagementUpdateTests
{
    private static readonly Guid TenantA = Guid.Parse("0d1e2f3a-4b5c-4d6e-9f7a-8b9c0d1e2f3a");
    private static readonly Guid TenantB = Guid.Parse("1e2f3a4b-5c6d-4e7f-8a8b-9c0d1e2f3a4b");

    [Fact]
    public async Task Update_LeasedDetails_ChangesTheUnitAndWritesItsAudit()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.UpdateAsync(unit.Id, UnitDatabase.CreateLeasedDetails("ECO-09"), CancellationToken.None);
        UnitView? view = result.Unit;
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.NotNull(view);
        Assert.Equal("ECO-09", view.EconomicNumber);
        Assert.Equal(UnitOwnership.Leased, view.Ownership);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == unit.Id && candidate.Operation == AuditOperation.Modified);
        Assert.Equal("Unit", entry.EntityName);
    }

    [Fact]
    public async Task Update_SameEconomicNumber_Succeeds()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { WeightTons = 10.25m };
        UnitCommandResult result = await unitManagement.UpdateAsync(unit.Id, details, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task Update_EconomicNumberOfAnotherActiveUnit_ReturnsEconomicNumberTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-02");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.UpdateAsync(unit.Id, UnitDatabase.CreateDetails("ECO-02"), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.EconomicNumberTaken, result.Status);
    }

    [Fact]
    public async Task Update_InvalidLessor_ReturnsInvalidLessor()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantA, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitDetails details = UnitDatabase.CreateDetails("ECO-01") with { Ownership = UnitOwnership.Leased };
        UnitCommandResult result = await unitManagement.UpdateAsync(unit.Id, details, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.InvalidLessor, result.Status);
    }

    [Fact]
    public async Task Update_UnitOfAnotherCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Unit unit = await UnitDatabase.SeedUnitAsync(options, TenantB, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        UnitManagement unitManagement = new UnitManagement(context, new FixedCurrentTenant(TenantA));
        UnitCommandResult result = await unitManagement.UpdateAsync(unit.Id, UnitDatabase.CreateDetails("ECO-01"), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.NotFound, result.Status);
    }
}
