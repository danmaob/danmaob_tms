using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DanmaobTms.Infrastructure.Persistence;

public sealed class TenantWriteInterceptor : SaveChangesInterceptor
{
    public static string ForeignTenantMessage { get; } = "A company entity can only be saved by its own company.";

    private readonly ICurrentTenant _currentTenant;

    public TenantWriteInterceptor(ICurrentTenant currentTenant)
    {
        _currentTenant = currentTenant;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        RejectForeignTenantEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        RejectForeignTenantEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void RejectForeignTenantEntities(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        List<ITenantOwned> changedEntities = context.ChangeTracker.Entries<ITenantOwned>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(entry => entry.Entity)
            .ToList();

        if (changedEntities.Count is 0)
        {
            return;
        }

        Guid activeTenantId = _currentTenant.TenantId;

        if (changedEntities.Any(entity => entity.TenantId != activeTenantId))
        {
            throw new InvalidOperationException(ForeignTenantMessage);
        }
    }
}
