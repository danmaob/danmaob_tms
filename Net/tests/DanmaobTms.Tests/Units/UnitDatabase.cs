using System;
using System.Threading.Tasks;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Units;

public static class UnitDatabase
{
    public static UnitDetails CreateDetails(string economicNumber)
    {
        return new UnitDetails(economicNumber, "Kenworth", "T680", "TPAF01", "0X2XTXZ0X5X0X3X2X1X0", "T3S2", 9.5m, "501AA1", 2022, "Seguros Atlas", "RC-123456", null, null, UnitOwnership.Owned, null);
    }

    public static UnitDetails CreateLeasedDetails(string economicNumber)
    {
        return new UnitDetails(economicNumber, "Freightliner", "Cascadia", "TPAF01", "0X2XTXZ0X5X0X3X2X1X0", "T3S2", 9.8m, "502BB2", 2023, "Seguros Atlas", "RC-654321", "GNP Seguros", "MA-7788", UnitOwnership.Leased, new UnitLessor("Arrendadora del Bajio", "ABA010101AB1", null, null, "PT03"));
    }

    public static async Task<Unit> SeedUnitAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string economicNumber)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Unit unit = new Unit(tenantId, CreateDetails(economicNumber));
        context.Set<Unit>().Add(unit);
        await context.SaveChangesAsync();
        return unit;
    }

    public static async Task DeactivateUnitAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid unitId)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Unit unit = await context.Set<Unit>().SingleAsync(candidate => candidate.Id == unitId);
        unit.Deactivate();
        await context.SaveChangesAsync();
    }
}
