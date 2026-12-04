using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Infrastructure.Persistence;

public class TmsDbContext : DbContext
{
    public const string TenantFilterName = "TenantFilter";

    private readonly ICurrentTenant _currentTenant;

    private readonly ICurrentUser _currentUser;

    private readonly TimeProvider _timeProvider;

    public TmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant, ICurrentUser currentUser, TimeProvider timeProvider) : base(options)
    {
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _timeProvider = timeProvider;
    }

    public Guid CurrentTenantId => _currentTenant.TenantId;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(new TenantWriteInterceptor(_currentTenant));
        optionsBuilder.AddInterceptors(new AuditInterceptor(_currentUser, _timeProvider));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TmsDbContext).Assembly);
        ApplyTenantFilters(modelBuilder);
    }

    private void ApplyTenantFilters(ModelBuilder modelBuilder)
    {
        List<IMutableEntityType> entityTypes = modelBuilder.Model.GetEntityTypes().ToList();

        foreach (IMutableEntityType entityType in entityTypes)
        {
            if (entityType.BaseType is not null)
            {
                continue;
            }

            if (typeof(ITenantOwned).IsAssignableFrom(entityType.ClrType) == false)
            {
                continue;
            }

            ParameterExpression parameter = Expression.Parameter(entityType.ClrType, "entity");
            MemberExpression entityTenant = Expression.Property(parameter, nameof(ITenantOwned.TenantId));
            MemberExpression currentTenant = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
            BinaryExpression equal = Expression.Equal(entityTenant, currentTenant);
            LambdaExpression filter = Expression.Lambda(equal, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(TenantFilterName, filter);
        }
    }
}
