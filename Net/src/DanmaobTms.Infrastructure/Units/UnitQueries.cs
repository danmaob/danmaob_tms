using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Units;

public static class UnitQueries
{
    public static async Task<bool> IsEconomicNumberTakenAsync(TmsDbContext context, string economicNumber, Guid exceptUnitId, CancellationToken cancellationToken)
    {
        return await context.Set<Unit>().AnyAsync(candidate => candidate.IsActive && candidate.EconomicNumber == economicNumber && candidate.Id != exceptUnitId, cancellationToken);
    }

    public static IQueryable<Unit> Search(IQueryable<Unit> query, string text)
    {
        return query.Where(candidate => candidate.EconomicNumber.Contains(text) || candidate.Plate.Contains(text));
    }

    public static UnitLessor? ToLessor(Unit unit)
    {
        if (unit.LessorName is null)
        {
            return null;
        }

        return new UnitLessor(unit.LessorName, unit.LessorRfc, unit.LessorForeignTaxId, unit.LessorTaxResidence, unit.LessorTransportPart ?? string.Empty);
    }

    public static UnitView ToView(Unit unit)
    {
        return new UnitView(unit.Id, unit.EconomicNumber, unit.Brand, unit.Model, unit.PermitType, unit.PermitNumber, unit.VehicleConfiguration, unit.WeightTons, unit.Plate, unit.ModelYear, unit.LiabilityInsurer, unit.LiabilityPolicy, unit.EnvironmentalInsurer, unit.EnvironmentalPolicy, unit.Ownership, ToLessor(unit), unit.IsActive);
    }
}
