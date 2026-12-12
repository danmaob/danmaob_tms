using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DanmaobTms.Infrastructure.Persistence;

public sealed class AuditInterceptor : SaveChangesInterceptor
{
    public const string MaskedValue = "***";
    public const string CustomerAccountIdPropertyName = "CustomerAccountId";
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;

    public AuditInterceptor(ICurrentUser currentUser, TimeProvider timeProvider)
    {
        _currentUser = currentUser;
        _timeProvider = timeProvider;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        AddAuditEntries(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        AddAuditEntries(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AddAuditEntries(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        List<EntityEntry<IAudited>> changedEntries = context.ChangeTracker.Entries<IAudited>()
            .Where(entry => entry.State == EntityState.Added
                || entry.State == EntityState.Modified
                || entry.State == EntityState.Deleted)
            .ToList();

        if (changedEntries.Count is 0)
        {
            return;
        }

        Guid? userId = _currentUser.UserId;
        DateTimeOffset occurredAt = _timeProvider.GetUtcNow();
        List<AuditEntry> auditEntries = new List<AuditEntry>();

        foreach (EntityEntry<IAudited> entry in changedEntries)
        {
            AuditOperation operation = AuditOperation.Modified;
            string? oldValues = null;
            string? newValues = null;

            if (entry.State == EntityState.Added)
            {
                operation = AuditOperation.Created;
                newValues = Serialize(entry.Properties, false);
            }

            if (entry.State == EntityState.Deleted)
            {
                operation = AuditOperation.Deleted;
                oldValues = Serialize(entry.Properties, true);
            }

            if (entry.State == EntityState.Modified)
            {
                List<PropertyEntry> modifiedProperties = entry.Properties.Where(property => property.IsModified && IsAudited(property)).ToList();
                if (modifiedProperties.Count is 0)
                {
                    continue;
                }

                oldValues = Serialize(modifiedProperties, true);
                newValues = Serialize(modifiedProperties, false);
            }

            Guid? tenantId = null;
            if (entry.Entity is ITenantOwned tenantOwned)
            {
                tenantId = tenantOwned.TenantId;
            }

            Guid? customerAccountId = FindCustomerAccountId(entry);

            auditEntries.Add(new AuditEntry(tenantId, customerAccountId, userId, entry.Metadata.ClrType.Name, entry.Entity.Id, operation, oldValues, newValues, occurredAt));
        }

        context.Set<AuditEntry>().AddRange(auditEntries);
    }

    private static string Serialize(IEnumerable<PropertyEntry> properties, bool useOriginalValues)
    {
        Dictionary<string, object?> values = new Dictionary<string, object?>();

        foreach (PropertyEntry property in properties)
        {
            if (IsAudited(property) == false)
            {
                continue;
            }

            object? value = property.CurrentValue;

            if (useOriginalValues)
            {
                value = property.OriginalValue;
            }

            if (property.Metadata.PropertyInfo?.GetCustomAttribute<SensitiveDataAttribute>() is not null)
            {
                value = MaskedValue;
            }

            values.Add(property.Metadata.Name, value);
        }

        return JsonSerializer.Serialize(values);
    }

    private static bool IsAudited(PropertyEntry property)
    {
        return property.Metadata.PropertyInfo?.GetCustomAttribute<NotAuditedAttribute>() is null;
    }

    private static Guid? FindCustomerAccountId(EntityEntry entry)
    {
        IProperty? property = entry.Metadata.FindProperty(CustomerAccountIdPropertyName);
        if (property is null)
        {
            return null;
        }

        if (entry.Property(CustomerAccountIdPropertyName).CurrentValue is Guid customerAccountId)
        {
            return customerAccountId;
        }

        return null;
    }
}
