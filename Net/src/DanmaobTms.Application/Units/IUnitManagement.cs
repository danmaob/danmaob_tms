using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Units;

namespace DanmaobTms.Application.Units;

public interface IUnitManagement
{
    public Task<UnitListResult> ListAsync(string? search, bool includeInactive, int page, int pageSize, CancellationToken cancellationToken);

    public Task<UnitView?> GetAsync(Guid unitId, CancellationToken cancellationToken);

    public Task<UnitCommandResult> CreateAsync(UnitDetails details, CancellationToken cancellationToken);

    public Task<UnitCommandResult> UpdateAsync(Guid unitId, UnitDetails details, CancellationToken cancellationToken);

    public Task<UnitCommandResult> DeactivateAsync(Guid unitId, CancellationToken cancellationToken);

    public Task<UnitCommandResult> ReactivateAsync(Guid unitId, CancellationToken cancellationToken);
}
