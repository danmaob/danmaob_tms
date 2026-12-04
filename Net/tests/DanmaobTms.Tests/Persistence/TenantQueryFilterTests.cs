using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class TenantQueryFilterTests
{
    private static SampleTmsDbContext CreateContext()
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SampleTmsDbContext(options, new UnresolvedCurrentTenant());
    }

    private sealed class SampleRecord : TenantOwnedEntity
    {
        public SampleRecord(Guid tenantId) : base(tenantId)
        {
        }

        private SampleRecord()
        {
        }
    }

    private sealed class SampleTmsDbContext : TmsDbContext
    {
        public SampleTmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant)
            : base(options, currentTenant, new SystemCurrentUser(), TimeProvider.System)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SampleRecord>()
                .HasKey(record => record.Id);

            modelBuilder.Entity<SampleRecord>()
                .Property(record => record.TenantId);

            base.OnModelCreating(modelBuilder);
        }
    }

    [Fact]
    public void Model_EveryTenantOwnedEntity_HasTenantFilter()
    {
        using SampleTmsDbContext context = CreateContext();

        List<IEntityType> tenantEntityTypes = context.Model.GetEntityTypes()
            .Where(entityType => entityType.BaseType is null)
            .Where(entityType => typeof(ITenantOwned).IsAssignableFrom(entityType.ClrType))
            .ToList();

        Assert.Contains(tenantEntityTypes, entityType => entityType.ClrType == typeof(SampleRecord));

        foreach (IEntityType entityType in tenantEntityTypes)
        {
            Assert.NotNull(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
        }
    }

    [Fact]
    public void Query_WithoutActiveTenant_ThrowsInvalidOperationException()
    {
        using SampleTmsDbContext context = CreateContext();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => context.Set<SampleRecord>().ToList());

        Assert.Contains("No active tenant has been resolved for this request.", exception.ToString());
    }
}
